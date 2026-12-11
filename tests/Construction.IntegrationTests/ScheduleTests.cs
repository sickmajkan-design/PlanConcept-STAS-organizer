using Construction.Application.Common.Exceptions;
using Construction.Application.Features.Absences.Commands.DeleteAbsence;
using Construction.Application.Features.Absences.Commands.RequestAbsence;
using Construction.Application.Features.Absences.Commands.ReviewAbsence;
using Construction.Application.Features.Absences.Models;
using Construction.Application.Features.Absences.Queries.GetAbsences;
using Construction.Application.Features.Absences.Queries.GetSchedule;
using Construction.Application.Features.Employees.Commands.AssignEmployeeToProject;
using Construction.Application.Features.Employees.Commands.RemoveEmployeeFromProject;
using Construction.Domain.Entities;
using Construction.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Construction.IntegrationTests;

/// <summary>
/// The schedule runs against PostgreSQL because its two central rules are
/// exclusion constraints over date ranges — something no in-memory provider
/// has — and because the board is one query whose whole point is not being
/// fifty.
/// </summary>
[Collection(DatabaseCollection.Name)]
public class ScheduleTests : IntegrationTestBase
{
    public ScheduleTests(DatabaseFixture fixture) : base(fixture)
    {
    }

    /// <summary>
    /// The next Monday. A fixed date stops working once it is more than the 90 days an absence may be backdated, which
    /// is what turned fourteen of these tests red; relative to today they keep their meaning.
    /// </summary>
    private static readonly DateOnly Monday = NextMonday();

    private static DateOnly NextMonday()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var days = ((int)DayOfWeek.Monday - (int)today.DayOfWeek + 7) % 7;

        return today.AddDays(days == 0 ? 7 : days);
    }

    private static void ActAs(TestScope scope, User user, Guid? employeeId = null) =>
        scope.CurrentUser.SignInAs(user.Id, user.Role, employeeId, user.Email);

    // ---- postings --------------------------------------------------------

    [Fact]
    public async Task An_assignment_without_dates_starts_today_and_runs_on()
    {
        // What the model meant before it had dates; existing callers keep working.
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var project = await InScope(scope => TestData.SeedProjectAsync(scope));

        await InScope(scope => scope.Send(
            new AssignEmployeeToProjectCommand(employee.Id, project.Id)));

        var posting = await InScope(scope => scope.Db.EmployeeProjects
            .Where(ep => ep.EmployeeId == employee.Id)
            .SingleAsync());

        Assert.Equal(DateOnly.FromDateTime(DateTime.UtcNow), posting.StartDate);
        Assert.Null(posting.EndDate);
    }

    [Fact]
    public async Task The_same_person_can_move_between_sites_through_the_week()
    {
        // The whole reason assignments grew dates.
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var first = await InScope(scope => TestData.SeedProjectAsync(scope));
        var second = await InScope(scope => TestData.SeedProjectAsync(scope));

        await InScope(scope => scope.Send(
            new AssignEmployeeToProjectCommand(employee.Id, first.Id)
            {
                StartDate = Monday,
                EndDate = Monday.AddDays(2)
            }));

        await InScope(scope => scope.Send(
            new AssignEmployeeToProjectCommand(employee.Id, second.Id)
            {
                StartDate = Monday.AddDays(3),
                EndDate = Monday.AddDays(4)
            }));

        var count = await InScope(scope =>
            scope.Db.EmployeeProjects.CountAsync(ep => ep.EmployeeId == employee.Id));

        Assert.Equal(2, count);
    }

    [Fact]
    public async Task The_same_person_may_cover_two_sites_at_once()
    {
        // A supervisor doing exactly this is real; forbidding it would make
        // the board lie about where people are.
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var first = await InScope(scope => TestData.SeedProjectAsync(scope));
        var second = await InScope(scope => TestData.SeedProjectAsync(scope));

        foreach (var project in new[] { first, second })
        {
            await InScope(scope => scope.Send(
                new AssignEmployeeToProjectCommand(employee.Id, project.Id)
                {
                    StartDate = Monday,
                    EndDate = Monday.AddDays(4)
                }));
        }

        var count = await InScope(scope =>
            scope.Db.EmployeeProjects.CountAsync(ep => ep.EmployeeId == employee.Id));

        Assert.Equal(2, count);
    }

    [Fact]
    public async Task Posting_someone_to_a_site_they_are_already_on_extends_it()
    {
        // This used to be refused as a data-entry mistake, and refusing it was
        // wrong. A day is the smallest unit a posting has, so "taken off this
        // morning, needs to go back on this afternoon" and "assigned twice by
        // accident" are the same request at this resolution — and the office
        // almost always means keep them on. So the posting already there is
        // stretched to cover what was asked, rather than a second one being
        // created beside it.
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var project = await InScope(scope => TestData.SeedProjectAsync(scope));

        await InScope(scope => scope.Send(
            new AssignEmployeeToProjectCommand(employee.Id, project.Id)
            {
                StartDate = Monday,
                EndDate = Monday.AddDays(4)
            }));

        await InScope(scope => scope.Send(
            new AssignEmployeeToProjectCommand(employee.Id, project.Id)
            {
                StartDate = Monday.AddDays(2),
                EndDate = Monday.AddDays(6)
            }));

        var postings = await InScope(scope => scope.Db.EmployeeProjects
            .Where(ep => ep.EmployeeId == employee.Id && ep.ProjectId == project.Id)
            .ToListAsync());

        var posting = Assert.Single(postings);

        // The start is not dragged forward. Somebody has been on this site
        // since Monday and the second request does not unsay that.
        Assert.Equal(Monday, posting.StartDate);
        Assert.Equal(Monday.AddDays(6), posting.EndDate);
    }

    [Fact]
    public async Task An_earlier_start_on_a_posting_already_there_moves_it_back()
    {
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var project = await InScope(scope => TestData.SeedProjectAsync(scope));

        await InScope(scope => scope.Send(
            new AssignEmployeeToProjectCommand(employee.Id, project.Id)
            {
                StartDate = Monday.AddDays(2),
                EndDate = Monday.AddDays(4)
            }));

        await InScope(scope => scope.Send(
            new AssignEmployeeToProjectCommand(employee.Id, project.Id)
            {
                StartDate = Monday,
                EndDate = Monday.AddDays(4)
            }));

        var posting = await InScope(scope => scope.Db.EmployeeProjects
            .SingleAsync(ep => ep.EmployeeId == employee.Id && ep.ProjectId == project.Id));

        Assert.Equal(Monday, posting.StartDate);
    }

    [Fact]
    public async Task Posting_again_never_shortens_an_open_or_longer_posting()
    {
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var project = await InScope(scope => TestData.SeedProjectAsync(scope));

        Task PostAsync(DateOnly from, DateOnly? to) => InScope(scope => scope.Send(
            new AssignEmployeeToProjectCommand(employee.Id, project.Id) { StartDate = from, EndDate = to }));

        Task<EmployeeProject> PostingAsync() => InScope(scope => scope.Db.EmployeeProjects
            .AsNoTracking().SingleAsync(ep => ep.EmployeeId == employee.Id && ep.ProjectId == project.Id));

        await PostAsync(Monday, Monday.AddDays(10));
        await PostAsync(Monday.AddDays(2), Monday.AddDays(2));
        Assert.Equal(Monday.AddDays(10), (await PostingAsync()).EndDate);

        await PostAsync(Monday.AddDays(3), null);
        await PostAsync(Monday.AddDays(4), Monday.AddDays(4));
        var posting = await PostingAsync();
        Assert.Equal(Monday, posting.StartDate);
        Assert.Null(posting.EndDate);
    }

    [Fact]
    public async Task Returning_to_a_site_later_is_a_second_posting()
    {
        // The old composite key made this unrepresentable.
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var project = await InScope(scope => TestData.SeedProjectAsync(scope));

        await InScope(scope => scope.Send(
            new AssignEmployeeToProjectCommand(employee.Id, project.Id)
            {
                StartDate = Monday,
                EndDate = Monday.AddDays(4)
            }));

        await InScope(scope => scope.Send(
            new AssignEmployeeToProjectCommand(employee.Id, project.Id)
            {
                StartDate = Monday.AddDays(30),
                EndDate = Monday.AddDays(34)
            }));

        var count = await InScope(scope => scope.Db.EmployeeProjects
            .CountAsync(ep => ep.EmployeeId == employee.Id && ep.ProjectId == project.Id));

        Assert.Equal(2, count);
    }

    [Fact]
    public async Task Removing_someone_from_a_site_closes_the_posting_rather_than_erasing_it()
    {
        // They were there; deleting it would make the board disagree with the
        // timesheets sitting next to it.
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var project = await InScope(scope => TestData.SeedProjectAsync(scope));

        await InScope(scope => scope.Send(
            new AssignEmployeeToProjectCommand(employee.Id, project.Id)
            {
                StartDate = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-10)
            }));

        await InScope(scope => scope.Send(
            new RemoveEmployeeFromProjectCommand(employee.Id, project.Id)));

        var posting = await InScope(scope => scope.Db.EmployeeProjects
            .Where(ep => ep.EmployeeId == employee.Id)
            .SingleAsync());

        Assert.Equal(DateOnly.FromDateTime(DateTime.UtcNow), posting.EndDate);
    }

    [Fact]
    public async Task Removing_a_posting_that_has_not_started_deletes_it()
    {
        // It never happened, so there is nothing to preserve.
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var project = await InScope(scope => TestData.SeedProjectAsync(scope));

        await InScope(scope => scope.Send(
            new AssignEmployeeToProjectCommand(employee.Id, project.Id)
            {
                StartDate = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(7)
            }));

        await InScope(scope => scope.Send(
            new RemoveEmployeeFromProjectCommand(employee.Id, project.Id)));

        var remaining = await InScope(scope =>
            scope.Db.EmployeeProjects.CountAsync(ep => ep.EmployeeId == employee.Id));

        Assert.Equal(0, remaining);
    }

    // ---- absences --------------------------------------------------------

    [Fact]
    public async Task A_worker_books_their_own_leave_as_a_request()
    {
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var worker = await InScope(scope =>
            TestData.SeedUserAsync(scope, UserRole.Worker, employee.Id));

        var absence = await InScope(scope =>
        {
            ActAs(scope, worker, employee.Id);
            return scope.Send(new RequestAbsenceCommand
            {
                StartDate = Monday,
                EndDate = Monday.AddDays(4)
            });
        });

        Assert.Equal(AbsenceStatus.Requested, absence.Status);
        Assert.Equal(5, absence.DayCount);
    }

    [Fact]
    public async Task A_worker_cannot_book_leave_for_somebody_else()
    {
        var mine = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var theirs = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var worker = await InScope(scope =>
            TestData.SeedUserAsync(scope, UserRole.Worker, mine.Id));

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => InScope(scope =>
        {
            ActAs(scope, worker, mine.Id);
            return scope.Send(new RequestAbsenceCommand
            {
                EmployeeId = theirs.Id,
                StartDate = Monday,
                EndDate = Monday
            });
        }));
    }

    [Fact]
    public async Task A_worker_cannot_grant_their_own_leave()
    {
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var worker = await InScope(scope =>
            TestData.SeedUserAsync(scope, UserRole.Worker, employee.Id));

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => InScope(scope =>
        {
            ActAs(scope, worker, employee.Id);
            return scope.Send(new RequestAbsenceCommand
            {
                StartDate = Monday,
                EndDate = Monday,
                Approve = true
            });
        }));
    }

    [Fact]
    public async Task Nobody_grants_their_own_leave_whatever_their_role()
    {
        // The same control the timesheets carry: without it, a foreman's own
        // holiday approves itself.
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var foreman = await InScope(scope =>
            TestData.SeedUserAsync(scope, UserRole.Foreman, employee.Id));

        var absence = await InScope(scope =>
        {
            ActAs(scope, foreman, employee.Id);
            return scope.Send(new RequestAbsenceCommand
            {
                StartDate = Monday,
                EndDate = Monday.AddDays(2)
            });
        });

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => InScope(scope =>
        {
            ActAs(scope, foreman, employee.Id);
            return scope.Send(new ReviewAbsenceCommand
            {
                Id = absence.Id,
                Approve = true
            });
        }));
    }

    [Fact]
    public async Task Two_granted_absences_cannot_cover_the_same_day()
    {
        var (employee, reviewer) = await SeedReviewablePairAsync();

        await InScope(scope =>
        {
            ActAs(scope, reviewer);
            return scope.Send(new RequestAbsenceCommand
            {
                EmployeeId = employee.Id,
                StartDate = Monday,
                EndDate = Monday.AddDays(6),
                Approve = true
            });
        });

        await Assert.ThrowsAsync<ConflictException>(() => InScope(scope =>
        {
            ActAs(scope, reviewer);
            return scope.Send(new RequestAbsenceCommand
            {
                EmployeeId = employee.Id,
                Type = AbsenceType.SickLeave,
                StartDate = Monday.AddDays(3),
                EndDate = Monday.AddDays(9),
                Approve = true
            });
        }));
    }

    [Fact]
    public async Task Two_unanswered_requests_may_overlap()
    {
        // A request is a question, not a fact: somebody asked twice.
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var worker = await InScope(scope =>
            TestData.SeedUserAsync(scope, UserRole.Worker, employee.Id));

        foreach (var _ in Enumerable.Range(0, 2))
        {
            await InScope(scope =>
            {
                ActAs(scope, worker, employee.Id);
                return scope.Send(new RequestAbsenceCommand
                {
                    StartDate = Monday,
                    EndDate = Monday.AddDays(4)
                });
            });
        }

        var count = await InScope(scope =>
            scope.Db.Absences.CountAsync(a => a.EmployeeId == employee.Id));

        Assert.Equal(2, count);
    }

    [Fact]
    public async Task Refusing_leave_keeps_the_reason()
    {
        var (employee, reviewer) = await SeedReviewablePairAsync();

        var absence = await InScope(scope =>
        {
            ActAs(scope, reviewer);
            return scope.Send(new RequestAbsenceCommand
            {
                EmployeeId = employee.Id,
                StartDate = Monday,
                EndDate = Monday.AddDays(2)
            });
        });

        var refused = await InScope(scope =>
        {
            ActAs(scope, reviewer);
            return scope.Send(new ReviewAbsenceCommand
            {
                Id = absence.Id,
                Approve = false,
                Note = "Rok na gradilištu te sedmice"
            });
        });

        Assert.Equal(AbsenceStatus.Rejected, refused.Status);
        Assert.Equal("Rok na gradilištu te sedmice", refused.ReviewNote);
    }

    [Fact]
    public async Task The_person_is_told_when_their_leave_is_granted_or_refused()
    {
        var (employee, reviewer) = await SeedReviewablePairAsync();
        var worker = await InScope(scope =>
            TestData.SeedUserAsync(scope, UserRole.Worker, employee.Id));

        var granted = await InScope(scope =>
        {
            ActAs(scope, reviewer);
            return scope.Send(new RequestAbsenceCommand
            {
                EmployeeId = employee.Id,
                StartDate = Monday,
                EndDate = Monday.AddDays(1)
            });
        });
        var refused = await InScope(scope =>
        {
            ActAs(scope, reviewer);
            return scope.Send(new RequestAbsenceCommand
            {
                EmployeeId = employee.Id,
                StartDate = Monday.AddDays(7),
                EndDate = Monday.AddDays(8)
            });
        });

        await InScope(scope =>
        {
            ActAs(scope, reviewer);
            return scope.Send(new ReviewAbsenceCommand { Id = granted.Id, Approve = true });
        });
        await InScope(scope =>
        {
            ActAs(scope, reviewer);
            return scope.Send(new ReviewAbsenceCommand
            {
                Id = refused.Id,
                Approve = false,
                Note = "Rok na gradilištu"
            });
        });

        var decisions = await InScope(scope => scope.Db.Notifications
            .Where(n => n.UserId == worker.Id && n.Type == NotificationType.AbsenceDecided)
            .Select(n => n.DataJson)
            .ToListAsync());

        var parsed = decisions
            .Select(d => System.Text.Json.JsonDocument.Parse(d!).RootElement)
            .ToList();

        Assert.Equal(2, parsed.Count);
        Assert.Contains(parsed, d => d.GetProperty("decision").GetString() == "Approved");
        Assert.Contains(parsed, d =>
            d.GetProperty("decision").GetString() == "Rejected" &&
            d.GetProperty("note").GetString() == "Rok na gradilištu");
    }

    [Fact]
    public async Task Waiting_on_a_reviewer_covers_undecided_requests_and_proposed_changes()
    {
        var (employee, reviewer) = await SeedReviewablePairAsync();

        var undecided = await InScope(scope =>
        {
            ActAs(scope, reviewer);
            return scope.Send(new RequestAbsenceCommand
            {
                EmployeeId = employee.Id,
                StartDate = Monday,
                EndDate = Monday
            });
        });
        var granted = await InScope(scope =>
        {
            ActAs(scope, reviewer);
            return scope.Send(new RequestAbsenceCommand
            {
                EmployeeId = employee.Id,
                StartDate = Monday.AddDays(7),
                EndDate = Monday.AddDays(7)
            });
        });
        await InScope(scope =>
        {
            ActAs(scope, reviewer);
            return scope.Send(new ReviewAbsenceCommand { Id = granted.Id, Approve = true });
        });

        var waiting = await InScope(scope =>
        {
            ActAs(scope, reviewer);
            return scope.Send(new GetAbsencesQuery { WaitingOnReviewer = true });
        });

        // Other tests leave waiting requests in the shared database, so check ours rather than the whole list.
        Assert.Contains(waiting.Items, a => a.Id == undecided.Id);
        Assert.DoesNotContain(waiting.Items, a => a.Id == granted.Id);
    }

    [Fact]
    public async Task A_worker_withdraws_their_own_unanswered_request()
    {
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var worker = await InScope(scope =>
            TestData.SeedUserAsync(scope, UserRole.Worker, employee.Id));

        var absence = await InScope(scope =>
        {
            ActAs(scope, worker, employee.Id);
            return scope.Send(new RequestAbsenceCommand
            {
                StartDate = Monday,
                EndDate = Monday.AddDays(2)
            });
        });

        await InScope(scope =>
        {
            ActAs(scope, worker, employee.Id);
            return scope.Send(new DeleteAbsenceCommand(absence.Id));
        });

        // Withdrawn, not erased: a supervisor who half-planned around it can
        // still see it was asked for and taken back.
        var status = await InScope(scope => scope.Db.Absences
            .Where(a => a.Id == absence.Id)
            .Select(a => a.Status)
            .SingleAsync());

        Assert.Equal(AbsenceStatus.Cancelled, status);
    }

    [Fact]
    public async Task A_worker_cannot_withdraw_leave_already_granted()
    {
        var (employee, reviewer) = await SeedReviewablePairAsync();
        var worker = await InScope(scope =>
            TestData.SeedUserAsync(scope, UserRole.Worker, employee.Id));

        var absence = await InScope(scope =>
        {
            ActAs(scope, reviewer);
            return scope.Send(new RequestAbsenceCommand
            {
                EmployeeId = employee.Id,
                StartDate = Monday,
                EndDate = Monday.AddDays(2),
                Approve = true
            });
        });

        await Assert.ThrowsAsync<ConflictException>(() => InScope(scope =>
        {
            ActAs(scope, worker, employee.Id);
            return scope.Send(new DeleteAbsenceCommand(absence.Id));
        }));
    }

    [Fact]
    public async Task A_worker_sees_only_their_own_leave()
    {
        var mine = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var theirs = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var worker = await InScope(scope =>
            TestData.SeedUserAsync(scope, UserRole.Worker, mine.Id));
        var admin = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Admin));

        foreach (var employeeId in new[] { mine.Id, theirs.Id })
        {
            await InScope(scope =>
            {
                ActAs(scope, admin);
                return scope.Send(new RequestAbsenceCommand
                {
                    EmployeeId = employeeId,
                    StartDate = Monday,
                    EndDate = Monday.AddDays(2)
                });
            });
        }

        var visible = await InScope(scope =>
        {
            ActAs(scope, worker, mine.Id);
            return scope.Send(new GetAbsencesQuery { EmployeeId = theirs.Id, PageSize = 50 });
        });

        Assert.All(visible.Items, a => Assert.Equal(mine.Id, a.EmployeeId));
    }

    // ---- the board -------------------------------------------------------

    [Fact]
    public async Task The_board_clips_a_posting_to_the_window()
    {
        // An open-ended posting begun last year has no visible start inside
        // this week; sending the real dates would make every client repeat the
        // same arithmetic.
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var project = await InScope(scope => TestData.SeedProjectAsync(scope));
        var foremanEmployee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var foreman = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Foreman, foremanEmployee.Id));

        await InScope(scope => scope.Send(
            new AssignEmployeeToProjectCommand(employee.Id, project.Id)
            {
                StartDate = Monday.AddDays(-90)
            }));
        // The foreman is on the same site, so it is theirs to see (SiteScope).
        await InScope(scope => scope.Send(
            new AssignEmployeeToProjectCommand(foremanEmployee.Id, project.Id)
            {
                StartDate = Monday.AddDays(-90)
            }));

        var schedule = await InScope(scope =>
        {
            ActAs(scope, foreman, foremanEmployee.Id);
            return scope.Send(new GetScheduleQuery
            {
                From = Monday,
                To = Monday.AddDays(6),
                AssignedOnly = true
            });
        });

        var row = Assert.Single(schedule.Rows, r => r.EmployeeId == employee.Id);
        var posting = Assert.Single(row.Assignments);

        Assert.Equal(Monday, posting.From);
        Assert.Equal(Monday.AddDays(6), posting.To);
        Assert.True(posting.ContinuesAfter);
    }

    [Fact]
    public async Task The_board_shows_granted_leave_and_not_a_pending_request()
    {
        // A board that greys somebody out on the strength of an unanswered
        // request would have work planned around leave nobody granted.
        var (employee, reviewer) = await SeedReviewablePairAsync();
        var pendingEmployee = await InScope(scope => TestData.SeedEmployeeAsync(scope));

        await InScope(scope =>
        {
            ActAs(scope, reviewer);
            return scope.Send(new RequestAbsenceCommand
            {
                EmployeeId = employee.Id,
                StartDate = Monday,
                EndDate = Monday.AddDays(2),
                Approve = true
            });
        });

        await InScope(scope =>
        {
            ActAs(scope, reviewer);
            return scope.Send(new RequestAbsenceCommand
            {
                EmployeeId = pendingEmployee.Id,
                StartDate = Monday,
                EndDate = Monday.AddDays(2)
            });
        });

        var schedule = await InScope(scope =>
        {
            ActAs(scope, reviewer);
            return scope.Send(new GetScheduleQuery
            {
                From = Monday,
                To = Monday.AddDays(6)
            });
        });

        var granted = Assert.Single(schedule.Rows, r => r.EmployeeId == employee.Id);
        Assert.Single(granted.Absences);

        var pending = Assert.Single(schedule.Rows, r => r.EmployeeId == pendingEmployee.Id);
        Assert.Empty(pending.Absences);
    }

    [Fact]
    public async Task The_board_includes_people_with_nothing_on_them()
    {
        // Exactly who an unrestricted supervisor is looking for when filling a gap. A foreman
        // or project manager has no such company-wide pool — only their own crew (SiteScope) —
        // so this is read as an admin.
        var free = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var admin = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Admin));

        var schedule = await InScope(scope =>
        {
            ActAs(scope, admin);
            return scope.Send(new GetScheduleQuery
            {
                From = Monday,
                To = Monday.AddDays(6)
            });
        });

        var row = Assert.Single(schedule.Rows, r => r.EmployeeId == free.Id);

        Assert.Empty(row.Assignments);
        Assert.Empty(row.Absences);
    }

    [Fact]
    public async Task A_worker_gets_their_own_line_and_nobody_elses()
    {
        // What the phone shows: where am I this week. Narrowed rather than
        // refused, so a worker asking about a site sees their own posting to
        // it and not the crew list.
        var mine = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var theirs = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var project = await InScope(scope => TestData.SeedProjectAsync(scope));
        var worker = await InScope(scope =>
            TestData.SeedUserAsync(scope, UserRole.Worker, mine.Id));

        foreach (var employee in new[] { mine, theirs })
        {
            await InScope(scope => scope.Send(
                new AssignEmployeeToProjectCommand(employee.Id, project.Id)
                {
                    StartDate = Monday,
                    EndDate = Monday.AddDays(4)
                }));
        }

        var schedule = await InScope(scope =>
        {
            ActAs(scope, worker, mine.Id);
            return scope.Send(new GetScheduleQuery
            {
                From = Monday,
                To = Monday.AddDays(6)
            });
        });

        var row = Assert.Single(schedule.Rows);

        Assert.Equal(mine.Id, row.EmployeeId);
        Assert.Single(row.Assignments);
    }

    [Fact]
    public async Task An_account_with_no_employee_record_gets_an_empty_board()
    {
        // Falling through to everybody's schedule would turn an unlinked
        // account into a staff directory.
        await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var orphan = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Worker));

        var schedule = await InScope(scope =>
        {
            ActAs(scope, orphan);
            return scope.Send(new GetScheduleQuery
            {
                From = Monday,
                To = Monday.AddDays(6)
            });
        });

        Assert.Empty(schedule.Rows);
    }

    [Fact]
    public async Task A_worker_sees_their_own_granted_leave_on_their_line()
    {
        var (employee, reviewer) = await SeedReviewablePairAsync();
        var worker = await InScope(scope =>
            TestData.SeedUserAsync(scope, UserRole.Worker, employee.Id));

        await InScope(scope =>
        {
            ActAs(scope, reviewer);
            return scope.Send(new RequestAbsenceCommand
            {
                EmployeeId = employee.Id,
                StartDate = Monday,
                EndDate = Monday.AddDays(2),
                Approve = true
            });
        });

        var schedule = await InScope(scope =>
        {
            ActAs(scope, worker, employee.Id);
            return scope.Send(new GetScheduleQuery
            {
                From = Monday,
                To = Monday.AddDays(6)
            });
        });

        var row = Assert.Single(schedule.Rows);

        Assert.Single(row.Absences);
    }

    [Fact]
    public async Task A_window_wider_than_the_limit_is_refused()
    {
        var foreman = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Foreman));

        await Assert.ThrowsAsync<Construction.Application.Common.Exceptions.ValidationException>(
            () => InScope(scope =>
            {
                ActAs(scope, foreman);
                return scope.Send(new GetScheduleQuery
                {
                    From = Monday,
                    To = Monday.AddDays(GetScheduleQuery.MaxDays + 10)
                });
            }));
    }

    private async Task<(Employee Employee, User Reviewer)> SeedReviewablePairAsync()
    {
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var reviewer = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Admin));

        return (employee, reviewer);
    }
}
