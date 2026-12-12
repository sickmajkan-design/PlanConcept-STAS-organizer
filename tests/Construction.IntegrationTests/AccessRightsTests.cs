using Construction.Application.Common.Exceptions;
using Construction.Application.Features.Authentication.Commands.ChangePassword;
using Construction.Application.Features.Certificates;
using Construction.Application.Features.Invitations;
using Construction.Application.Features.Privacy.Commands.ErasePersonalData;
using Construction.Application.Features.Attachments;
using Construction.Application.Features.Attachments.Commands.UploadAttachment;
using Construction.Application.Features.Attachments.Models;
using Construction.Application.Features.Attachments.Queries.GetAttachmentContent;
using Construction.Application.Features.Attachments.Queries.GetAttachments;
using Construction.Application.Features.Audit;
using Construction.Application.Features.Audit.Queries.GetAuditTrail;
using Construction.Application.Features.Accommodations.Queries.GetAccommodationById;
using Construction.Application.Features.Accommodations.Queries.GetAccommodations;
using Construction.Application.Features.Costs.Commands.SetAccommodationRate;
using Construction.Application.Features.Planning;
using Construction.Application.Features.Users.Commands.SetUserPassword;
using Construction.Application.Features.Vehicles.Queries.GetVehicleByQrCode;
using Construction.Domain.Entities;
using Construction.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Construction.IntegrationTests;

/// <summary>What a role alone must not open: amounts, other people's sign-ins and other people's sites.</summary>
[Collection(DatabaseCollection.Name)]
public class AccessRightsTests : IntegrationTestBase
{
    public AccessRightsTests(DatabaseFixture fixture) : base(fixture)
    {
    }

    private static readonly DateOnly Start = new(2026, 1, 1);

    private Task<User> UserAsync(UserRole role, FinanceAccess finance = FinanceAccess.None, Guid? employeeId = null) =>
        InScope(async scope =>
        {
            var user = await TestData.SeedUserAsync(scope, role, employeeId);
            user.FinanceAccess = finance;
            await scope.Db.SaveChangesAsync();
            return user;
        });

    private Task<T> AsAsync<T>(User user, Func<TestScope, Task<T>> action) =>
        InScope(scope =>
        {
            scope.CurrentUser.SignInAs(user.Id, user.Role, user.EmployeeId, user.Email);
            return action(scope);
        });

    private Task<(Employee Employee, Project Own, Project Other)> SitesAsync() =>
        InScope(async scope =>
        {
            var employee = await TestData.SeedEmployeeAsync(scope);
            var own = await TestData.SeedProjectAsync(scope);
            var other = await TestData.SeedProjectAsync(scope);
            scope.Db.EmployeeProjects.Add(new EmployeeProject { EmployeeId = employee.Id, ProjectId = own.Id, StartDate = Start });
            await scope.Db.SaveChangesAsync();
            return (employee, own, other);
        });

    [Fact]
    public async Task History_keeps_who_changed_a_rate_but_not_the_amount_without_the_finance_right()
    {
        var boss = await UserAsync(UserRole.SuperAdmin);
        var admin = await UserAsync(UserRole.Admin);

        var rate = await AsAsync(boss, scope => TestData.SeedVehicleRentalRateAsync(scope));

        var query = new GetAuditTrailQuery { EntityName = nameof(VehicleRentalRate), EntityId = rate.Id };

        var forBoss = await AsAsync(boss, scope => scope.Send(query));
        var forAdmin = await AsAsync(admin, scope => scope.Send(query));

        Assert.Contains("350", Assert.Single(forBoss.Items).Changes["MonthlyAmount"].To);
        Assert.Equal(AuditVisibility.Hidden, Assert.Single(forAdmin.Items).Changes["MonthlyAmount"].To);
    }

    [Fact]
    public async Task A_foreman_opens_a_lease_only_with_the_finance_right_and_only_where_their_people_live()
    {
        var boss = await UserAsync(UserRole.SuperAdmin);
        var (employee, own, _) = await SitesAsync();
        var (mine, elsewhere) = await InScope(async scope =>
        {
            var lived = await TestData.SeedAccommodationAsync(scope);
            var strange = await TestData.SeedAccommodationAsync(scope);
            scope.Db.AccommodationStays.Add(new AccommodationStay
            {
                AccommodationId = lived.Id, EmployeeId = employee.Id, ProjectId = own.Id, StartDate = Start,
            });
            await scope.Db.SaveChangesAsync();
            return (lived.Id, strange.Id);
        });

        Task<AttachmentDto> Upload(Guid accommodationId, AttachmentCategory category) => AsAsync(boss, scope =>
        {
            var bytes = new MemoryStream(TestFiles.WithSignature("ugovor.pdf", "sadrzaj"));
            return scope.Send(new UploadAttachmentCommand
            {
                OwnerType = AttachmentOwnerType.Accommodation, OwnerId = accommodationId, Category = category,
                FileName = "ugovor.pdf", SizeBytes = bytes.Length, Content = bytes,
            });
        });

        var lease = await Upload(mine, AttachmentCategory.Contract);
        var photo = await Upload(mine, AttachmentCategory.Photo);
        var strangers = await Upload(elsewhere, AttachmentCategory.Photo);

        var foreman = await UserAsync(UserRole.Foreman, employeeId: employee.Id);

        Task<IReadOnlyList<AttachmentDto>> List(User user, Guid accommodationId) => AsAsync(user, scope =>
            scope.Send(new GetAttachmentsQuery { OwnerType = AttachmentOwnerType.Accommodation, OwnerId = accommodationId }));

        Assert.Equal(photo.Id, Assert.Single(await List(foreman, mine)).Id);
        Assert.Empty(await List(foreman, elsewhere));
        await Assert.ThrowsAnyAsync<NotFoundException>(() => AsAsync(foreman, scope => scope.Send(new GetAttachmentContentQuery(lease.Id))));
        await Assert.ThrowsAnyAsync<NotFoundException>(() => AsAsync(foreman, scope => scope.Send(new GetAttachmentContentQuery(strangers.Id))));

        await InScope(async scope =>
        {
            (await scope.Db.Users.FindAsync(foreman.Id))!.FinanceAccess = FinanceAccess.Full;
            await scope.Db.SaveChangesAsync();
            return true;
        });

        Assert.Equal(2, (await List(foreman, mine)).Count);
    }

    [Fact]
    public async Task An_account_that_sees_more_keeps_its_sign_in_from_one_that_sees_less()
    {
        var admin = await UserAsync(UserRole.Admin);
        var withFinance = await UserAsync(UserRole.ProjectManager, FinanceAccess.Full);
        var reset = new SetUserPasswordCommand { Id = withFinance.Id, NewPassword = "Nova-Lozinka-2026!" };

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => AsAsync(admin, async scope =>
        {
            await scope.Send(reset);
            return true;
        }));

        var trusted = await UserAsync(UserRole.Admin, FinanceAccess.Full);

        await AsAsync(trusted, async scope =>
        {
            await scope.Send(reset);
            return true;
        });
    }

    [Fact]
    public async Task Housing_rent_is_written_only_with_the_finance_right()
    {
        var accommodation = await InScope(scope => TestData.SeedAccommodationAsync(scope));
        var command = new SetAccommodationRateCommand { AccommodationId = accommodation.Id, Amount = 400m, StartDate = Start };

        var foreman = await UserAsync(UserRole.Foreman);
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => AsAsync(foreman, scope => scope.Send(command)));

        var trusted = await UserAsync(UserRole.Admin, FinanceAccess.Full);
        Assert.Equal(400m, (await AsAsync(trusted, scope => scope.Send(command))).Amount);
    }

    [Fact]
    public async Task An_admin_without_the_finance_right_sees_no_rent_or_deposit()
    {
        var accommodation = await InScope(async scope =>
        {
            var housing = await TestData.SeedAccommodationAsync(scope);
            housing.DepositAmount = 999m;
            await TestData.SeedAccommodationRateAsync(scope, housing.Id);
            await scope.Db.SaveChangesAsync();
            return housing;
        });

        var admin = await UserAsync(UserRole.Admin);
        var one = await AsAsync(admin, scope => scope.Send(new GetAccommodationByIdQuery(accommodation.Id)));
        var listed = (await AsAsync(admin, scope => scope.Send(new GetAccommodationsQuery { PageSize = 100 })))
            .Items.Single(a => a.Id == accommodation.Id);

        foreach (var seen in new[] { one, listed })
        {
            Assert.Null(seen.CurrentMonthlyAmount);
            Assert.Null(seen.CurrentProvider);
            Assert.Null(seen.DepositAmount);
        }

        var trusted = await UserAsync(UserRole.Admin, FinanceAccess.Full);
        Assert.Equal(999m, (await AsAsync(trusted, scope => scope.Send(new GetAccommodationByIdQuery(accommodation.Id)))).DepositAmount);
    }

    [Fact]
    public async Task A_worker_scanning_a_vehicle_gets_no_rental_price()
    {
        var code = $"QR-{Guid.NewGuid():N}";
        await InScope(async scope =>
        {
            var vehicle = await TestData.SeedVehicleAsync(scope);
            vehicle.QrCode = code;
            await TestData.SeedVehicleRentalRateAsync(scope, vehicle.Id);
            return true;
        });

        var worker = await UserAsync(UserRole.Worker);
        var boss = await UserAsync(UserRole.SuperAdmin);

        Assert.Null((await AsAsync(worker, scope => scope.Send(new GetVehicleByQrCodeQuery(code)))).CurrentRentalMonthlyAmount);
        Assert.Equal(350m, (await AsAsync(boss, scope => scope.Send(new GetVehicleByQrCodeQuery(code)))).CurrentRentalMonthlyAmount);
    }

    [Fact]
    public async Task A_project_manager_cannot_post_themself_to_someone_elses_site_through_the_schedule()
    {
        var (employee, own, other) = await SitesAsync();
        var manager = await UserAsync(UserRole.ProjectManager, employeeId: employee.Id);
        var colleague = await InScope(scope => TestData.SeedEmployeeAsync(scope));

        Task<bool> Post(Guid who, Guid site) => AsAsync(manager, async scope =>
        {
            await scope.Send(new SetEmployeeScheduleCommand { EmployeeId = who, ProjectId = site, From = new(2026, 6, 1), To = new(2026, 6, 5) });
            return true;
        });

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => Post(employee.Id, other.Id));
        Assert.True(await Post(employee.Id, own.Id));
        Assert.True(await Post(colleague.Id, other.Id));
    }

    [Fact]
    public async Task A_project_manager_keeps_certificates_of_their_own_people_only()
    {
        var (employee, own, other) = await SitesAsync();
        var manager = await UserAsync(UserRole.ProjectManager, employeeId: employee.Id);
        var (mine, strange) = await InScope(async scope =>
        {
            var here = await TestData.SeedEmployeeAsync(scope);
            var there = await TestData.SeedEmployeeAsync(scope);
            scope.Db.EmployeeProjects.Add(new EmployeeProject { EmployeeId = here.Id, ProjectId = own.Id, StartDate = Start });
            scope.Db.EmployeeProjects.Add(new EmployeeProject { EmployeeId = there.Id, ProjectId = other.Id, StartDate = Start });
            await scope.Db.SaveChangesAsync();
            return (here.Id, there.Id);
        });

        Task<CertificateDto> Save(Guid who) => AsAsync(manager, scope =>
            scope.Send(new SaveEmployeeCertificateCommand { EmployeeId = who, Name = "Rad na visini" }));

        await Save(mine);
        await Assert.ThrowsAnyAsync<NotFoundException>(() => Save(strange));
    }

    [Fact]
    public async Task A_contractor_is_invited_as_a_worker_only()
    {
        var boss = await UserAsync(UserRole.SuperAdmin);
        var contractor = await InScope(async scope =>
        {
            var employee = await TestData.SeedEmployeeAsync(scope);
            employee.Type = EmployeeType.Subcontractor;
            await scope.Db.SaveChangesAsync();
            return employee.Id;
        });

        await Assert.ThrowsAsync<ConflictException>(() => AsAsync(boss, scope =>
            scope.Send(new CreateEmployeeInvitationCommand { EmployeeId = contractor, Role = UserRole.Foreman })));
    }

    [Fact]
    public async Task Changing_the_password_cancels_a_reset_link_already_sent()
    {
        var user = await UserAsync(UserRole.Admin);
        var link = await InScope(async scope =>
        {
            var reset = new PasswordResetToken { UserId = user.Id, TokenHash = Guid.NewGuid().ToString("N"), ExpiresAt = DateTime.UtcNow.AddHours(1) };
            scope.Db.PasswordResetTokens.Add(reset);
            await scope.Db.SaveChangesAsync();
            return reset.Id;
        });

        await AsAsync(user, async scope =>
        {
            await scope.Send(new ChangePasswordCommand { CurrentPassword = TestData.Password, NewPassword = "Nova-Lozinka-2026!" });
            return true;
        });

        Assert.NotNull(await InScope(async scope => (await scope.Db.PasswordResetTokens.FindAsync(link))!.UsedAt));
    }

    [Fact]
    public async Task Erasing_a_person_takes_their_data_out_of_the_history_and_ends_their_sessions()
    {
        var boss = await UserAsync(UserRole.SuperAdmin);
        var (employeeId, userId) = await InScope(async scope =>
        {
            var employee = await TestData.SeedEmployeeAsync(scope);
            employee.Phone = "061 123 456";
            await scope.Db.SaveChangesAsync();
            var user = await TestData.SeedUserAsync(scope, UserRole.Worker, employee.Id);
            scope.Db.UserSessions.Add(new UserSession { UserId = user.Id, StartedAt = DateTime.UtcNow, LastSeenAt = DateTime.UtcNow });
            scope.Db.EmployeeInvitations.Add(new EmployeeInvitation
            {
                EmployeeId = employee.Id, TokenHash = Guid.NewGuid().ToString("N"), ExpiresAt = DateTime.UtcNow.AddDays(1),
            });
            await scope.Db.SaveChangesAsync();
            return (employee.Id, user.Id);
        });

        await AsAsync(boss, scope => scope.Send(new ErasePersonalDataCommand { EmployeeId = employeeId, Reason = "Zahtjev radnika" }));

        await InScope(async scope =>
        {
            Assert.False(await scope.Db.UserSessions.AnyAsync(x => x.UserId == userId));
            Assert.False(await scope.Db.EmployeeInvitations.AnyAsync(x => x.EmployeeId == employeeId));
            var history = await scope.Db.AuditEntries.Where(a => a.EntityId == employeeId).Select(a => a.ChangesJson).ToListAsync();
            Assert.DoesNotContain(history, h => h.Contains("061 123 456"));
            return true;
        });
    }
}
