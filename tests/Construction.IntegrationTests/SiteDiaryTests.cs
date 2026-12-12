using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Construction.Application.Common.Exceptions;
using Construction.Application.Features.SiteDiary;
using Construction.Application.Features.StorageCleanup;
using Construction.Domain.Entities;
using Construction.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Construction.IntegrationTests;

/// <summary>The work diary: who may write a day, what is filled in by itself, and what locking freezes.</summary>
[Collection(DatabaseCollection.Name)]
public class SiteDiaryTests : IntegrationTestBase
{
    /// <summary>A Wednesday at noon.</summary>
    private static readonly DateTime Now = new(2026, 6, 17, 12, 0, 0, DateTimeKind.Utc);

    private static readonly DateOnly Today = new(2026, 6, 17);
    private static readonly DateOnly Yesterday = new(2026, 6, 16);

    public SiteDiaryTests(DatabaseFixture fixture) : base(fixture)
    {
    }

    private sealed record Site(Guid ProjectId, User Foreman, User Manager, User Admin, Employee Worker);

    private async Task<Site> SiteAsync()
    {
        await InScope(scope =>
        {
            scope.Clock.FreezeAt(Now);
            return Task.FromResult(0);
        });

        return await InScope(async scope =>
        {
            var project = await TestData.SeedProjectAsync(scope);
            var foremanEmployee = await TestData.SeedEmployeeAsync(scope);
            var managerEmployee = await TestData.SeedEmployeeAsync(scope);
            var worker = await TestData.SeedEmployeeAsync(scope, firstName: "Petar", lastName: "Petrović");
            var foreman = await TestData.SeedUserAsync(scope, UserRole.Foreman, foremanEmployee.Id);
            var manager = await TestData.SeedUserAsync(scope, UserRole.ProjectManager, managerEmployee.Id);
            var admin = await TestData.SeedUserAsync(scope, UserRole.Admin);

            foreach (var id in new[] { foremanEmployee.Id, managerEmployee.Id, worker.Id })
            {
                scope.Db.EmployeeProjects.Add(new EmployeeProject
                {
                    EmployeeId = id,
                    ProjectId = project.Id,
                    StartDate = new DateOnly(2026, 1, 1),
                    AssignedAt = Now,
                });
            }

            await scope.Db.SaveChangesAsync();

            return new Site(project.Id, foreman, manager, admin, worker);
        });
    }

    private Task<T> As<T>(User user, Func<TestScope, Task<T>> action) =>
        InScope(scope =>
        {
            scope.CurrentUser.SignInAs(user.Id, user.Role, user.EmployeeId, user.Email);
            return action(scope);
        });

    private Task Send(User user, MediatR.IRequest request) =>
        As(user, async scope =>
        {
            await scope.Send(request);
            return 0;
        });

    private Task<DiaryDayDto> Day(User user, Site site, DateOnly date) =>
        As(user, scope => scope.Send(new GetDiaryDayQuery(site.ProjectId, date)));

    private static SaveDiaryDayCommand Save(Site site, DateOnly date, uint? version = null, string? text = "Zidanje") =>
        new() { ProjectId = site.ProjectId, Date = date, WorkText = text, Version = version };

    private static TimeEntry Shift(Site site, DateTime start, TimeSpan? length, TimeEntryStatus status, int breakMinutes = 0) =>
        new()
        {
            EmployeeId = site.Worker.Id,
            ProjectId = site.ProjectId,
            StartedAt = start,
            EndedAt = start + length,
            BreakMinutes = breakMinutes,
            Status = status,
            WorkType = WorkType.Regular,
        };

    private Task AddShifts(params TimeEntry[] shifts) =>
        InScope(async scope =>
        {
            scope.Db.TimeEntries.AddRange(shifts);
            await scope.Db.SaveChangesAsync();
            return 0;
        });

    /// <summary>docs/PRAVILA_SATI.md.</summary>
    [Fact]
    public async Task Hours_of_a_day_are_floored_per_shift_keep_the_night_with_its_first_day_and_leave_rejected_and_running_out()
    {
        var site = await SiteAsync();
        var lastOfMay = new DateOnly(2026, 5, 31);
        var night = lastOfMay.ToDateTime(new TimeOnly(22, 0), DateTimeKind.Utc);

        await AddShifts(
            // Eight hours and 45 seconds into June, half an hour of break: 450 minutes of 31 May.
            Shift(site, night, new TimeSpan(8, 0, 45), TimeEntryStatus.Approved, breakMinutes: 30),
            Shift(site, night.AddHours(-12), new TimeSpan(2, 0, 45), TimeEntryStatus.Submitted),
            Shift(site, night.AddHours(-9), TimeSpan.FromHours(5), TimeEntryStatus.Rejected),
            Shift(site, night.AddHours(-3), null, TimeEntryStatus.InProgress));

        var may = await Day(site.Admin, site, lastOfMay);
        Assert.Equal(450 + 120, may.Live.Minutes);
        Assert.Equal(1, may.Live.RunningShifts);
        Assert.Equal(1, may.Live.Workers);

        var june = await Day(site.Admin, site, lastOfMay.AddDays(1));
        Assert.Equal(0, june.Live.Minutes);
        Assert.Equal(0, june.Live.Workers);

        var month = await As(site.Admin, scope => scope.Send(new GetDiaryMonthQuery(site.ProjectId, 2026, 5)));
        Assert.Equal(31, month.Count);
        Assert.Equal(450 + 120, month.Sum(d => d.Minutes));
    }

    [Fact]
    public async Task The_schedule_and_the_shifts_are_compared_and_approved_leave_is_not_missing()
    {
        var site = await SiteAsync();
        await AddShifts(Shift(site, Yesterday.ToDateTime(new TimeOnly(7, 0), DateTimeKind.Utc),
            TimeSpan.FromHours(8), TimeEntryStatus.Approved));

        var day = await Day(site.Foreman, site, Yesterday);
        // The foreman and the manager are posted to the site and clocked nothing.
        Assert.Equal(2, day.Mismatch.ScheduledWithoutShift.Count);
        Assert.Empty(day.Mismatch.ShiftWithoutSchedule);

        await InScope(async scope =>
        {
            scope.Db.Absences.Add(new Absence
            {
                EmployeeId = site.Foreman.EmployeeId!.Value,
                StartDate = Yesterday,
                EndDate = Yesterday,
                Status = AbsenceStatus.Approved,
            });
            await scope.Db.SaveChangesAsync();
            return 0;
        });

        Assert.Single((await Day(site.Foreman, site, Yesterday)).Mismatch.ScheduledWithoutShift);
    }

    [Fact]
    public async Task Equipment_is_what_stood_on_the_site_that_day()
    {
        var site = await SiteAsync();

        await InScope(async scope =>
        {
            var stays = await TestData.SeedToolAsync(scope, "Vibro ploča");
            var left = await TestData.SeedToolAsync(scope, "Mješalica");

            EquipmentHold Hold(Guid item, Guid? project, DateOnly from, DateOnly? to) =>
                new() { Kind = EquipmentKind.Tool, ItemId = item, ProjectId = project, From = from, To = to };

            // Seeding may already have written a row for the item's state; only the stretches below are wanted.
            scope.Db.EquipmentHolds.RemoveRange(scope.Db.EquipmentHolds.Where(h => h.ItemId == stays.Id || h.ItemId == left.Id));
            scope.Db.EquipmentHolds.AddRange(
                Hold(stays.Id, site.ProjectId, Today.AddDays(-10), null),
                Hold(left.Id, site.ProjectId, Today.AddDays(-10), Today.AddDays(-5)),
                Hold(left.Id, null, Today.AddDays(-4), null));
            await scope.Db.SaveChangesAsync();
            return 0;
        });

        Assert.Equal(["Vibro ploča"], (await Day(site.Admin, site, Yesterday)).Live.Equipment);
        Assert.Equal(2, (await Day(site.Admin, site, Today.AddDays(-7))).Live.Equipment.Count);
    }

    [Fact]
    public async Task A_stale_version_and_a_second_day_for_the_same_date_are_refused()
    {
        var site = await SiteAsync();

        await Send(site.Foreman, Save(site, Yesterday));
        await Assert.ThrowsAsync<ConflictException>(() => Send(site.Manager, Save(site, Yesterday)));

        var first = await Day(site.Foreman, site, Yesterday);

        await InScope(scope =>
        {
            scope.Clock.Advance(TimeSpan.FromSeconds(1));
            return Task.FromResult(0);
        });

        // Only a stoppage changes: the version still has to move.
        await Send(site.Foreman, Save(site, Yesterday, first.Version) with
        {
            Stalls = [new DiaryStallInput(DiaryStallReason.Material, 90, "opeka")],
        });

        await Assert.ThrowsAsync<ConflictException>(() => Send(site.Manager, Save(site, Yesterday, first.Version, "Drugo")));

        var saved = await Day(site.Foreman, site, Yesterday);
        Assert.Equal("Zidanje", saved.WorkText);
        Assert.Equal(90, Assert.Single(saved.Stalls).Minutes);
    }

    [Fact]
    public async Task The_snapshot_stays_as_locked_when_a_shift_is_corrected_later()
    {
        var site = await SiteAsync();
        var shift = Shift(site, Yesterday.ToDateTime(new TimeOnly(7, 0), DateTimeKind.Utc),
            TimeSpan.FromHours(8), TimeEntryStatus.Submitted);
        await AddShifts(shift);
        await Send(site.Foreman, Save(site, Yesterday));
        await Send(site.Foreman, new LockDiaryDayCommand(site.ProjectId, Yesterday));
        await Send(site.Foreman, new LockDiaryDayCommand(site.ProjectId, Yesterday));

        await InScope(async scope =>
        {
            var stored = await scope.Db.TimeEntries.SingleAsync(t => t.Id == shift.Id);
            stored.EndedAt = stored.StartedAt.AddHours(7);
            await scope.Db.SaveChangesAsync();
            return 0;
        });

        var day = await Day(site.Admin, site, Yesterday);
        Assert.Equal(DiaryStatus.Locked, day.Status);
        Assert.Equal(480, day.Snapshot!.Minutes);
        Assert.Equal(420, day.Live.Minutes);
        await Assert.ThrowsAsync<ConflictException>(() => Send(site.Admin, Save(site, Yesterday, day.Version)));
        await Assert.ThrowsAsync<ConflictException>(() => Send(site.Admin, new DeleteDiaryDayCommand(site.ProjectId, Yesterday)));
    }

    [Fact]
    public async Task A_lock_is_taken_back_for_ten_minutes_and_after_that_only_above_the_foreman_with_a_reason()
    {
        var site = await SiteAsync();
        await Send(site.Foreman, Save(site, Yesterday, text: null));
        await Assert.ThrowsAsync<ConflictException>(
            () => Send(site.Foreman, new LockDiaryDayCommand(site.ProjectId, Yesterday)));

        var version = (await Day(site.Foreman, site, Yesterday)).Version;
        await Send(site.Foreman, Save(site, Yesterday, version));
        var lockIt = new LockDiaryDayCommand(site.ProjectId, Yesterday);
        await Send(site.Foreman, lockIt);
        await Send(site.Foreman, new UnlockDiaryDayCommand(site.ProjectId, Yesterday, null));
        await Send(site.Foreman, lockIt);

        await InScope(scope =>
        {
            scope.Clock.Advance(TimeSpan.FromMinutes(11));
            return Task.FromResult(0);
        });

        await Assert.ThrowsAsync<ForbiddenAccessException>(
            () => Send(site.Foreman, new UnlockDiaryDayCommand(site.ProjectId, Yesterday, "greška")));
        await Assert.ThrowsAsync<ConflictException>(
            () => Send(site.Manager, new UnlockDiaryDayCommand(site.ProjectId, Yesterday, " ")));
        await Send(site.Manager, new UnlockDiaryDayCommand(site.ProjectId, Yesterday, "pogrešan sprat"));

        var day = await Day(site.Manager, site, Yesterday);
        Assert.Equal(DiaryStatus.Draft, day.Status);
        Assert.Null(day.Snapshot);
        Assert.Equal("pogrešan sprat", day.UnlockReason);
    }

    [Fact]
    public async Task Dates_and_other_peoples_sites_are_refused()
    {
        var site = await SiteAsync();
        var other = await SiteAsync();

        await Assert.ThrowsAsync<ConflictException>(() => Send(site.Admin, Save(site, Today.AddDays(1))));
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => Send(site.Foreman, Save(site, Today.AddDays(-15))));
        await Send(site.Foreman, Save(site, Today.AddDays(-14)));
        await Send(site.Manager, Save(site, Today.AddDays(-40)));

        await Assert.ThrowsAsync<HiddenRecordException>(() => Send(other.Foreman, Save(site, Today)));
        await Assert.ThrowsAsync<HiddenRecordException>(() => Day(other.Manager, site, Today));
        await Assert.ThrowsAsync<HiddenRecordException>(
            () => As(other.Foreman, scope => scope.Send(new GetDiaryMonthQuery(site.ProjectId, 2026, 6))));
        await Assert.ThrowsAsync<HiddenRecordException>(
            () => Send(other.Foreman, new LockDiaryDayCommand(site.ProjectId, Today.AddDays(-14))));
    }

    [Fact]
    public async Task The_overview_shows_missing_draft_and_locked_days_only_of_the_callers_sites()
    {
        var site = await SiteAsync();
        var other = await SiteAsync();
        var twoDaysAgo = Today.AddDays(-2);
        await AddShifts(Shift(site, twoDaysAgo.ToDateTime(new TimeOnly(7, 0), DateTimeKind.Utc),
            TimeSpan.FromHours(8), TimeEntryStatus.Approved));
        await Send(site.Foreman, Save(site, Yesterday));
        await Send(site.Foreman, new LockDiaryDayCommand(site.ProjectId, Yesterday));
        await Send(site.Foreman, Save(site, Today));
        await Send(other.Foreman, Save(other, Today));

        var overview = await As(site.Foreman, scope => scope.Send(new GetDiaryOverviewQuery()));

        var row = Assert.Single(overview.Sites);
        Assert.Equal(site.ProjectId, row.ProjectId);
        Assert.Equal(Today, overview.Days[^1]);
        Assert.Equal(
            [DiaryCellState.NoWork, DiaryCellState.Missing, DiaryCellState.Locked, DiaryCellState.Draft],
            row.Days.TakeLast(4));
    }

    private Task<Guid> AddPhoto(User user, Site site, Guid clientId) =>
        As(user, scope => scope.Send(new AddDiaryPhotoCommand
        {
            ProjectId = site.ProjectId,
            Date = Yesterday,
            ClientId = clientId,
            FileName = "slika.jpg",
            SizeBytes = 100,
            Content = new MemoryStream(TestFiles.WithSignature("slika.jpg", string.Empty)),
        }));

    [Fact]
    public async Task A_picture_sent_twice_is_one_picture_and_the_cleanup_leaves_it_alone()
    {
        var site = await SiteAsync();
        await Send(site.Foreman, Save(site, Yesterday));
        var clientId = Guid.NewGuid();

        var first = await AddPhoto(site.Foreman, site, clientId);
        Assert.Equal(first, await AddPhoto(site.Foreman, site, clientId));
        Assert.Single((await Day(site.Foreman, site, Yesterday)).Photos);

        var owner = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.SuperAdmin));
        // Past the grace a young file has, so only being referenced keeps it.
        await InScope(scope =>
        {
            scope.Clock.FreezeAt(DateTime.UtcNow.AddDays(3));
            return Task.FromResult(0);
        });
        await As(owner, scope => scope.Send(new RunStorageCleanupCommand(StorageCleanupKind.OrphanFiles)));

        var content = await As(site.Admin, scope => scope.Send(new GetDiaryPhotoQuery(site.ProjectId, Yesterday, first)));
        using (content.Content)
        {
            Assert.Equal("image/jpeg", content.ContentType);
        }
    }

    [Fact]
    public async Task A_deleted_draft_makes_room_for_a_new_one()
    {
        var site = await SiteAsync();
        await Send(site.Foreman, Save(site, Yesterday));
        await Send(site.Admin, new DeleteDiaryDayCommand(site.ProjectId, Yesterday));
        Assert.False((await Day(site.Admin, site, Yesterday)).Exists);
        await Send(site.Foreman, Save(site, Yesterday));
    }
}

/// <summary>The diary's routes and who is let in at the door.</summary>
[Collection(ApiCollection.Name)]
public class SiteDiaryHttpTests
{
    private readonly ApiFixture _api;

    public SiteDiaryHttpTests(ApiFixture api) => _api = api;

    [Fact]
    public async Task A_day_is_written_with_a_picture_and_locked_over_http_and_a_worker_is_refused()
    {
        var projectId = await _api.InScope(async db =>
        {
            var project = new Project { Name = $"Diary {Guid.NewGuid():N}"[..16], Status = ProjectStatus.Active };
            db.Projects.Add(project);
            await db.SaveChangesAsync();
            return project.Id;
        });

        var date = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd");
        var path = $"/api/v1/projects/{projectId}/diary/{date}";
        using var office = _api.ClientAs(UserRole.Admin);
        using var worker = _api.ClientAs(UserRole.Worker);

        Assert.Equal(HttpStatusCode.Forbidden, (await worker.GetAsync(path)).StatusCode);

        var saved = await office.PutAsJsonAsync(path, new
        {
            workTypes = new[] { "Rebar", "Masonry" },
            weather = "Cloudy",
            stalls = new[] { new { reason = "Material", minutes = 90 } },
        });
        Assert.True(saved.StatusCode == HttpStatusCode.NoContent, await saved.Content.ReadAsStringAsync());

        var picture = new ByteArrayContent(TestFiles.WithSignature("photo.jpg", string.Empty));
        picture.Headers.ContentType = new("image/jpeg");
        var added = await office.PostAsync($"{path}/photos", new MultipartFormDataContent
        {
            { new StringContent(Guid.NewGuid().ToString()), "clientId" },
            { new StringContent("2026-06-16T09:40:00+02:00"), "takenAt" },
            { picture, "file", "slika.jpg" },
        });
        Assert.True(added.IsSuccessStatusCode, await added.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.NoContent, (await office.PostAsync($"{path}/lock", null)).StatusCode);

        var day = await office.GetFromJsonAsync<JsonElement>(path);
        Assert.Equal("Locked", day.GetProperty("status").GetString());
        Assert.Equal(2, day.GetProperty("workTypes").GetArrayLength());
        Assert.Equal(1, day.GetProperty("photos").GetArrayLength());

        var month = await office.GetAsync($"/api/projects/{projectId}/diary?year={date[..4]}&month={int.Parse(date[5..7])}");
        Assert.Equal(HttpStatusCode.OK, month.StatusCode);
    }
}
