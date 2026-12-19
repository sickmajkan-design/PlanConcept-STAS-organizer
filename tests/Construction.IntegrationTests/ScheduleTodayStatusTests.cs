using Construction.Application.Features.Assignments.Queries.GetAssignmentSchedule;
using Construction.Application.Features.Planning;
using Construction.Domain.Entities;
using Construction.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Construction.IntegrationTests;

/// <summary>Who counts as on site in the schedule today: a night shift past midnight does, a rejected shift does not.</summary>
[Collection(DatabaseCollection.Name)]
public class ScheduleTodayStatusTests : IntegrationTestBase
{
    public ScheduleTodayStatusTests(DatabaseFixture fixture) : base(fixture)
    {
    }

    private static readonly DateTime NowUtc = new(2026, 12, 10, 0, 30, 0, DateTimeKind.Utc);

    private async Task<ScheduleDayStatus> StatusAfterAsync(Func<Guid, Guid, TimeEntry> shift)
    {
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var site = await InScope(scope => TestData.SeedProjectAsync(scope));

        try
        {
            // Half past midnight on 10 December on the UTC company clock used by the suite.
            await InScope(scope => { scope.Clock.FreezeAt(NowUtc); return Task.FromResult(0); });

            return await RunAsync(employee.Id, site.Id, shift);
        }
        finally
        {
            await InScope(scope => { scope.Clock.Reset(); return Task.FromResult(0); });
        }
    }

    private async Task<ScheduleDayStatus> RunAsync(Guid employeeId, Guid siteId, Func<Guid, Guid, TimeEntry> shift)
    {
        var employee = new { Id = employeeId };
        var site = new { Id = siteId };

        await InScope(scope => scope.Db.Projects.Where(p => p.Id == site.Id)
            .ExecuteUpdateAsync(p => p.SetProperty(x => x.ShiftStartTime, new TimeOnly(22, 0))));
        await InScopeAs(UserRole.Admin, scope => scope.Send(new SetEmployeeScheduleCommand
        {
            EmployeeId = employee.Id,
            ProjectId = site.Id,
            From = new DateOnly(2026, 12, 8),
            To = new DateOnly(2026, 12, 20),
        }));

        await InScope(scope =>
        {
            scope.Db.TimeEntries.Add(shift(employee.Id, site.Id));
            return scope.Db.SaveChangesAsync();
        });

        var board = await InScopeAs(UserRole.Admin, scope => scope.Send(new GetAssignmentScheduleQuery
        {
            From = new DateOnly(2026, 12, 7),
        }));

        return board.Employees.Single(e => e.Id == employee.Id).Status;
    }

    [Fact]
    public async Task A_night_shift_still_running_past_midnight_is_on_site()
    {
        var status = await StatusAfterAsync((employee, site) => new TimeEntry
        {
            EmployeeId = employee,
            ProjectId = site,
            StartedAt = new DateTime(2026, 12, 9, 22, 0, 0, DateTimeKind.Utc),
            Status = TimeEntryStatus.InProgress,
            WorkType = WorkType.Regular,
        });

        Assert.Equal(ScheduleDayStatus.OnSite, status);
    }

    [Fact]
    public async Task A_rejected_shift_is_not_presence()
    {
        var status = await StatusAfterAsync((employee, site) => new TimeEntry
        {
            EmployeeId = employee,
            ProjectId = site,
            StartedAt = new DateTime(2026, 12, 10, 0, 10, 0, DateTimeKind.Utc),
            EndedAt = new DateTime(2026, 12, 10, 0, 20, 0, DateTimeKind.Utc),
            Status = TimeEntryStatus.Rejected,
            WorkType = WorkType.Regular,
        });

        Assert.Equal(ScheduleDayStatus.Expected, status);
    }

    [Fact]
    public async Task A_shift_left_open_for_more_than_sixteen_hours_is_a_forgotten_clock_out_not_presence()
    {
        var status = await StatusAfterAsync((employee, site) => new TimeEntry
        {
            EmployeeId = employee,
            ProjectId = site,
            StartedAt = new DateTime(2026, 12, 9, 6, 0, 0, DateTimeKind.Utc),
            Status = TimeEntryStatus.InProgress,
            WorkType = WorkType.Regular,
        });

        Assert.Equal(ScheduleDayStatus.Expected, status);
    }
}
