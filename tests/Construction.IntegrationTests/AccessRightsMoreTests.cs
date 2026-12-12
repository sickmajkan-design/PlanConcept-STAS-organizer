using Construction.Application.Common.Exceptions;
using Construction.Application.Features.Attachments.Commands.DeleteAttachment;
using Construction.Application.Features.Authentication.Commands.Login;
using Construction.Application.Features.Planning;
using Construction.Application.Features.WeeklySiteReports.Commands.CreateWeeklySiteReport;
using Construction.Domain.Entities;
using Construction.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Construction.IntegrationTests;

/// <summary>Smaller doors of the same kind as in <see cref="AccessRightsTests"/>.</summary>
[Collection(DatabaseCollection.Name)]
public class AccessRightsMoreTests : IntegrationTestBase
{
    public AccessRightsMoreTests(DatabaseFixture fixture) : base(fixture)
    {
    }

    private Task<T> AsAsync<T>(User user, Func<TestScope, Task<T>> action) =>
        InScope(scope =>
        {
            scope.CurrentUser.SignInAs(user.Id, user.Role, user.EmployeeId, user.Email);
            return action(scope);
        });

    private Task<User> UserAsync(UserRole role, Guid? employeeId = null) =>
        InScope(scope => TestData.SeedUserAsync(scope, role, employeeId));

    private static CreateWeeklySiteReportCommand Report(Guid projectId, Guid? employeeId, string? note = null)
    {
        var bytes = TestFiles.WithSignature("satnica.jpg", string.Empty);

        return new CreateWeeklySiteReportCommand
        {
            ProjectId = projectId,
            IsoYear = 2026,
            IsoWeek = 10,
            Type = WeeklyReportType.SignedHours,
            SubmittedByEmployeeId = employeeId,
            Note = note,
            Files = [new ReportFileInput("satnica.jpg", bytes.Length, new MemoryStream(bytes))],
            Lines = [],
        };
    }

    [Fact]
    public async Task A_signed_timesheet_is_not_an_administrators_to_delete()
    {
        var admin = await UserAsync(UserRole.Admin);
        var file = await InScope(async scope =>
        {
            var project = await TestData.SeedProjectAsync(scope);
            var sheet = new SignedTimesheet { ProjectId = project.Id, Year = 2026, IsoWeek = 10 };
            scope.Db.SignedTimesheets.Add(sheet);
            var attachment = new Attachment
            {
                SignedTimesheetId = sheet.Id, FileName = "potpisano.pdf", ContentType = "application/pdf",
                StorageKey = Guid.NewGuid().ToString("N"), SizeBytes = 1,
            };
            scope.Db.Attachments.Add(attachment);
            await scope.Db.SaveChangesAsync();
            return attachment.Id;
        });

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => AsAsync(admin, async scope =>
        {
            await scope.Send(new DeleteAttachmentCommand(file));
            return true;
        }));
    }

    [Fact]
    public async Task A_foreman_reports_only_a_site_they_were_on_in_that_week()
    {
        var (employee, left, stayed) = await InScope(async scope =>
        {
            var person = await TestData.SeedEmployeeAsync(scope);
            var old = await TestData.SeedProjectAsync(scope);
            var current = await TestData.SeedProjectAsync(scope);
            scope.Db.EmployeeProjects.Add(new EmployeeProject { EmployeeId = person.Id, ProjectId = old.Id, StartDate = new(2026, 1, 1), EndDate = new(2026, 2, 1) });
            scope.Db.EmployeeProjects.Add(new EmployeeProject { EmployeeId = person.Id, ProjectId = current.Id, StartDate = new(2026, 2, 2) });
            await scope.Db.SaveChangesAsync();
            return (person.Id, old.Id, current.Id);
        });
        var foreman = await UserAsync(UserRole.Foreman, employee);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => AsAsync(foreman, scope => scope.Send(Report(left, null))));
        await AsAsync(foreman, scope => scope.Send(Report(stayed, null)));
    }

    [Fact]
    public async Task The_forwarded_report_shows_typed_markup_as_text()
    {
        var office = await UserAsync(UserRole.Admin);
        var (projectId, employeeId) = await InScope(async scope =>
        {
            var settings = await scope.Db.CompanySettings.FirstOrDefaultAsync();
            if (settings is null)
            {
                settings = new CompanySettings { Name = "Firma" };
                scope.Db.CompanySettings.Add(settings);
            }

            settings.WeeklyReportsForwardEmail = "office@construction.test";
            await scope.Db.SaveChangesAsync();
            return ((await TestData.SeedProjectAsync(scope)).Id, (await TestData.SeedEmployeeAsync(scope)).Id);
        });
        var marker = $"m{Guid.NewGuid():N}";

        try
        {
            await AsAsync(office, scope => scope.Send(Report(projectId, employeeId, $"<img src=x {marker}>")));

            var mail = await InScope(async scope => (await scope.Db.OutboxMessages.AsNoTracking()
                .Select(m => m.PayloadJson).ToListAsync()).Single(p => p.Contains(marker)));
            var body = System.Text.Json.JsonDocument.Parse(mail).RootElement.EnumerateObject()
                .Select(p => p.Value.ToString()).Single(v => v.Contains(marker));

            Assert.DoesNotContain("<img", body);
        }
        finally
        {
            // The settings row is shared by every test of the collection.
            await InScope(async scope =>
            {
                await scope.Db.CompanySettings.ExecuteUpdateAsync(s => s.SetProperty(x => x.WeeklyReportsForwardEmail, (string?)null));
                return true;
            });
        }
    }

    [Fact]
    public async Task A_foreman_planner_decides_nothing_about_equipment_outside_their_unit()
    {
        var (employee, vehicle) = await InScope(async scope =>
        {
            var person = await TestData.SeedEmployeeAsync(scope);
            var unit = new Branch { Name = $"Unit {Guid.NewGuid():N}"[..14] };
            scope.Db.Branches.Add(unit);
            await scope.Db.SaveChangesAsync();
            unit.Path = Construction.Application.Features.Branches.BranchTree.Token(unit.Id);
            scope.Db.EmployeeBranches.Add(new EmployeeBranch { EmployeeId = person.Id, BranchId = unit.Id, StartDate = new(2026, 1, 1) });
            await scope.Db.SaveChangesAsync();
            return (person.Id, (await TestData.SeedVehicleAsync(scope)).Id);
        });
        var foreman = await InScope(async scope =>
        {
            var user = await TestData.SeedUserAsync(scope, UserRole.Foreman, employee);
            user.CanPlan = true;
            await scope.Db.SaveChangesAsync();
            return user;
        });

        await Assert.ThrowsAsync<NotFoundException>(() => AsAsync(foreman, scope => scope.Send(new DecideEquipmentCommand
        {
            Items = [new EquipmentChoiceItem { Kind = "Vehicle", Id = vehicle, Choice = EquipmentChoice.ToStore }],
        })));
    }

    [Fact]
    public async Task Guesses_sent_at_the_same_time_still_lock_the_account()
    {
        var user = await UserAsync(UserRole.Worker);

        await Task.WhenAll(Enumerable.Range(0, LoginCommandHandler.MaxFailedAttempts).Select(async _ =>
        {
            await Assert.ThrowsAsync<UnauthorizedException>(() => InScope(scope =>
                scope.Send(new LoginCommand { Email = user.Email, Password = "pogresna-lozinka-1" })));
        }));

        Assert.NotNull(await InScope(async scope => (await scope.Db.Users.AsNoTracking().SingleAsync(u => u.Id == user.Id)).LockoutEndsAt));
    }
}
