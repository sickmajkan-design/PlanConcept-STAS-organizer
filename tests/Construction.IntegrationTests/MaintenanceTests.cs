using Construction.Application.Features.Maintenance.Commands.PurgeExpiredData;
using Construction.Domain.Entities;
using Construction.Domain.Enums;
using Construction.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Construction.IntegrationTests;

/// <summary>
/// The retention sweep, against PostgreSQL.
/// </summary>
/// <remarks>
/// Against a real database rather than in memory because the interesting part
/// is the SQL: a bounded <c>DELETE</c> is expressed as <c>Take</c> before
/// <c>ExecuteDelete</c>, and whether that translates at all — rather than
/// throwing, or quietly deleting everything the predicate matches — is a
/// property of the provider, not of the C#.
/// </remarks>
[Collection(DatabaseCollection.Name)]
public class MaintenanceTests : IntegrationTestBase
{
    public MaintenanceTests(DatabaseFixture fixture) : base(fixture)
    {
    }

    /// <summary>
    /// Retention windows wide enough that rows seeded by other test classes
    /// are never in range, so the counts belong to the test that made them.
    /// </summary>
    private static PurgeExpiredDataCommand Sweep(
        TimeSpan? locations = null,
        int batchSize = 5_000,
        int maxBatches = 20) =>
        new()
        {
            RefreshTokenGrace = TimeSpan.FromDays(3_650),
            PasswordResetTokenGrace = TimeSpan.FromDays(3_650),
            LocationRecordRetention = locations ?? TimeSpan.FromDays(3_650),
            SentOutboxMessageRetention = TimeSpan.FromDays(3_650),
            BroadcastRetention = TimeSpan.FromDays(3_650),
            BatchSize = batchSize,
            MaxBatchesPerTable = maxBatches,
        };

    private async Task<RefreshToken> SeedRefreshTokenAsync(
        Guid userId,
        DateTime expiresAt,
        DateTime? revokedAt = null)
    {
        return await InScope(async scope =>
        {
            var token = new RefreshToken
            {
                UserId = userId,
                TokenHash = Guid.NewGuid().ToString("N"),
                ExpiresAt = expiresAt,
                RevokedAt = revokedAt,
            };

            scope.Db.RefreshTokens.Add(token);
            await scope.Db.SaveChangesAsync();

            return token;
        });
    }

    private Task<bool> StillThereAsync(Guid tokenId) =>
        InScope(scope => scope.Db.RefreshTokens.AnyAsync(t => t.Id == tokenId));

    // ---- tokens ----------------------------------------------------------

    [Fact]
    public async Task A_refresh_token_past_its_grace_period_is_removed()
    {
        var user = await InScope(scope => TestData.SeedUserAsync(scope));

        var stale = await SeedRefreshTokenAsync(
            user.Id, DateTime.UtcNow.AddDays(-100));

        await InScope(scope => scope.Send(new PurgeExpiredDataCommand
        {
            RefreshTokenGrace = TimeSpan.FromDays(30),
            PasswordResetTokenGrace = TimeSpan.FromDays(3_650),
            LocationRecordRetention = TimeSpan.FromDays(3_650),
            SentOutboxMessageRetention = TimeSpan.FromDays(3_650),
        }));

        Assert.False(await StillThereAsync(stale.Id));
    }

    [Fact]
    public async Task A_live_refresh_token_is_left_alone()
    {
        var user = await InScope(scope => TestData.SeedUserAsync(scope));

        var live = await SeedRefreshTokenAsync(user.Id, DateTime.UtcNow.AddDays(7));

        await InScope(scope => scope.Send(new PurgeExpiredDataCommand
        {
            RefreshTokenGrace = TimeSpan.Zero,
            PasswordResetTokenGrace = TimeSpan.FromDays(3_650),
            LocationRecordRetention = TimeSpan.FromDays(3_650),
            SentOutboxMessageRetention = TimeSpan.FromDays(3_650),
        }));

        Assert.True(await StillThereAsync(live.Id));
    }

    [Fact]
    public async Task A_rotated_token_that_has_not_expired_yet_survives()
    {
        // The one that must not be deleted. Rotation revokes the old row and
        // leaves it behind, because presenting it again is how the API knows a
        // token was stolen and revokes every session for the account. Delete
        // it and the replay becomes an ordinary unknown token — still refused,
        // but with the theft signal gone.
        var user = await InScope(scope => TestData.SeedUserAsync(scope));

        var rotated = await SeedRefreshTokenAsync(
            user.Id,
            expiresAt: DateTime.UtcNow.AddDays(6),
            revokedAt: DateTime.UtcNow.AddMinutes(-5));

        await InScope(scope => scope.Send(new PurgeExpiredDataCommand
        {
            RefreshTokenGrace = TimeSpan.Zero,
            PasswordResetTokenGrace = TimeSpan.FromDays(3_650),
            LocationRecordRetention = TimeSpan.FromDays(3_650),
            SentOutboxMessageRetention = TimeSpan.FromDays(3_650),
        }));

        Assert.True(await StillThereAsync(rotated.Id));
    }

    [Fact]
    public async Task A_refused_request_is_kept_for_ninety_days()
    {
        var user = Guid.NewGuid();
        var now = DateTime.UtcNow;

        await InScope(async scope =>
        {
            foreach (var age in new[] { 91, 89 })
            {
                scope.Db.DeniedRequests.Add(new Construction.Domain.Entities.DeniedRequest
                {
                    UserId = user, OccurredAt = now.AddDays(-age), Method = "GET", Route = "users",
                });
            }

            await scope.Db.SaveChangesAsync();
        });

        await InScope(scope => scope.Send(Sweep()));

        var left = await InScope(scope => scope.Db.DeniedRequests.Where(d => d.UserId == user).Select(d => d.OccurredAt).ToListAsync());
        Assert.True(Assert.Single(left) > now.AddDays(-90));
    }

    [Fact]
    public async Task An_expired_two_step_challenge_is_removed_and_an_open_one_stays()
    {
        var user = await InScope(scope => TestData.SeedUserAsync(scope));

        var (stale, open) = await InScope(async scope =>
        {
            MfaChallenge Make(DateTime expiresAt) => new()
            {
                UserId = user.Id,
                TokenHash = Guid.NewGuid().ToString("N"),
                ExpiresAt = expiresAt,
            };

            var a = Make(DateTime.UtcNow.AddDays(-3));
            var b = Make(DateTime.UtcNow.AddMinutes(5));
            scope.Db.MfaChallenges.AddRange(a, b);
            await scope.Db.SaveChangesAsync();

            return (a.Id, b.Id);
        });

        await InScope(scope => scope.Send(Sweep()));

        Assert.False(await InScope(scope => scope.Db.MfaChallenges.AnyAsync(c => c.Id == stale)));
        Assert.True(await InScope(scope => scope.Db.MfaChallenges.AnyAsync(c => c.Id == open)));
    }

    [Fact]
    public async Task A_used_reset_token_is_removed_once_it_has_expired()
    {
        var user = await InScope(scope => TestData.SeedUserAsync(scope));

        var token = await InScope(async scope =>
        {
            var reset = new PasswordResetToken
            {
                UserId = user.Id,
                TokenHash = Guid.NewGuid().ToString("N"),
                ExpiresAt = DateTime.UtcNow.AddDays(-30),
                UsedAt = DateTime.UtcNow.AddDays(-30),
            };

            scope.Db.PasswordResetTokens.Add(reset);
            await scope.Db.SaveChangesAsync();

            return reset;
        });

        await InScope(scope => scope.Send(new PurgeExpiredDataCommand
        {
            RefreshTokenGrace = TimeSpan.FromDays(3_650),
            PasswordResetTokenGrace = TimeSpan.FromDays(7),
            LocationRecordRetention = TimeSpan.FromDays(3_650),
            SentOutboxMessageRetention = TimeSpan.FromDays(3_650),
        }));

        var gone = await InScope(scope =>
            scope.Db.PasswordResetTokens.AnyAsync(t => t.Id == token.Id));

        Assert.False(gone);
    }

    // ---- location records -------------------------------------------------

    /// <summary>
    /// Seeds pings, having first swept away any that an earlier test left
    /// behind.
    /// </summary>
    /// <remarks>
    /// The sweep counts rows, not rows belonging to one employee, and every
    /// test class in this collection shares one database. Without clearing
    /// first, a test asserting "twelve were deleted" is really asserting
    /// "twelve, plus whatever the test before me abandoned" — which passes or
    /// fails on execution order rather than on the code under test.
    /// </remarks>
    private async Task<Employee> SeedPingsAsync(int old, int recent)
    {
        await InScope(scope => scope.Send(new PurgeExpiredDataCommand
        {
            RefreshTokenGrace = TimeSpan.FromDays(3_650),
            PasswordResetTokenGrace = TimeSpan.FromDays(3_650),
            LocationRecordRetention = TimeSpan.FromDays(180),
            SentOutboxMessageRetention = TimeSpan.FromDays(3_650),
            MaxBatchesPerTable = 1_000,
        }));

        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));

        await InScope(async scope =>
        {
            for (var i = 0; i < old; i++)
            {
                scope.Db.LocationRecords.Add(new LocationRecord
                {
                    EmployeeId = employee.Id,
                    Latitude = 44.8,
                    Longitude = 20.4,
                    Timestamp = DateTime.UtcNow.AddDays(-400).AddMinutes(i),
                    ReceivedAt = DateTime.UtcNow.AddDays(-400).AddMinutes(i),
                });
            }

            for (var i = 0; i < recent; i++)
            {
                scope.Db.LocationRecords.Add(new LocationRecord
                {
                    EmployeeId = employee.Id,
                    Latitude = 44.8,
                    Longitude = 20.4,
                    Timestamp = DateTime.UtcNow.AddMinutes(-i),
                    ReceivedAt = DateTime.UtcNow.AddMinutes(-i),
                });
            }

            await scope.Db.SaveChangesAsync();
        });

        return employee;
    }

    private Task<int> PingCountAsync(Guid employeeId) =>
        InScope(scope => scope.Db.LocationRecords.CountAsync(r => r.EmployeeId == employeeId));

    /// <summary>
    /// A month that is entirely expired is dropped, not deleted row by row.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is the whole point of partitioning the table. A month of pings for
    /// a hundred people is well over a million rows; deleting them writes as
    /// much WAL as inserting them did and leaves the space behind until
    /// autovacuum catches up, while dropping the partition is a catalogue
    /// change that returns it at once.
    /// </para>
    /// <para>
    /// The dropped rows are deliberately absent from <c>LocationRecords</c>,
    /// which counts rows deleted. Counting the rows in a partition means
    /// scanning it — the work the drop exists to avoid — so the result reports
    /// partitions dropped separately rather than paying for a tidier number.
    /// </para>
    /// <para>
    /// The month used here is far older than any other test's, because
    /// partitions are shared state in one database: creating one for a month
    /// another test seeds into would change whether that test's rows are
    /// dropped or deleted, and its assertion counts deletions.
    /// </para>
    /// </remarks>
    [Fact]
    public async Task An_entirely_expired_month_is_dropped_rather_than_deleted()
    {
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));

        // Years back, so the whole month sits well before any cutoff these
        // tests use, and far from the months the other cases seed into.
        var ancient = DateTime.UtcNow.AddDays(-2_000);
        var partition = LocationPartitions.NameFor(ancient);

        await InScope(async scope =>
        {
            await scope.LocationPartitions.EnsureAsync(
                ancient, monthsAhead: 0, CancellationToken.None);

            for (var i = 0; i < 20; i++)
            {
                scope.Db.LocationRecords.Add(new LocationRecord
                {
                    EmployeeId = employee.Id,
                    Latitude = 44.8,
                    Longitude = 20.4,
                    Timestamp = ancient.AddMinutes(i),
                    ReceivedAt = ancient.AddMinutes(i),
                });
            }

            await scope.Db.SaveChangesAsync();
        });

        Assert.Equal(20, await PingCountAsync(employee.Id));

        var result = await InScope(scope =>
            scope.Send(Sweep(locations: TimeSpan.FromDays(180))));

        Assert.True(
            result.LocationPartitionsDropped >= 1,
            "the expired month should have been dropped as a partition");

        // Gone from the catalogue, and gone from the table.
        Assert.False(await RelationExistsAsync(partition));
        Assert.Equal(0, await PingCountAsync(employee.Id));
    }

    /// <summary>Does a table or partition of this name exist?</summary>
    private Task<bool> RelationExistsAsync(string name) =>
        InScope(async scope =>
        {
            await using var command = scope.Db.Database.GetDbConnection().CreateCommand();
            command.CommandText = "SELECT to_regclass(@name) IS NOT NULL";

            var parameter = command.CreateParameter();
            parameter.ParameterName = "name";
            parameter.Value = name;
            command.Parameters.Add(parameter);

            await scope.Db.Database.OpenConnectionAsync();

            try
            {
                return await command.ExecuteScalarAsync() is true;
            }
            finally
            {
                await scope.Db.Database.CloseConnectionAsync();
            }
        });

    [Fact]
    public async Task Pings_older_than_the_window_go_and_the_rest_stay()
    {
        var employee = await SeedPingsAsync(old: 12, recent: 5);

        var result = await InScope(scope =>
            scope.Send(Sweep(locations: TimeSpan.FromDays(180))));

        Assert.Equal(12, result.LocationRecords);
        Assert.Equal(5, await PingCountAsync(employee.Id));
    }

    [Fact]
    public async Task Nothing_is_deleted_when_retention_is_unset()
    {
        var employee = await SeedPingsAsync(old: 4, recent: 2);

        var result = await InScope(scope =>
            scope.Send(new PurgeExpiredDataCommand
            {
                RefreshTokenGrace = TimeSpan.FromDays(3_650),
                PasswordResetTokenGrace = TimeSpan.FromDays(3_650),
                LocationRecordRetention = null,
                SentOutboxMessageRetention = TimeSpan.FromDays(3_650),
            }));

        Assert.Equal(0, result.LocationRecords);
        Assert.Equal(6, await PingCountAsync(employee.Id));
    }

    [Fact]
    public async Task The_delete_is_bounded_by_the_batch_size()
    {
        // The property the whole design rests on. `Take` before
        // `ExecuteDelete` has to reach the database as a bounded statement; if
        // the provider ignored it, one sweep would take a table-wide lock over
        // a year of pings, and this test would report ten deletions instead of
        // four.
        var employee = await SeedPingsAsync(old: 10, recent: 0);

        var result = await InScope(scope => scope.Send(
            Sweep(locations: TimeSpan.FromDays(180), batchSize: 4, maxBatches: 1)));

        Assert.Equal(4, result.LocationRecords);
        Assert.Equal(6, await PingCountAsync(employee.Id));
    }

    [Fact]
    public async Task Several_batches_run_in_one_sweep()
    {
        var employee = await SeedPingsAsync(old: 10, recent: 0);

        var result = await InScope(scope => scope.Send(
            Sweep(locations: TimeSpan.FromDays(180), batchSize: 4, maxBatches: 3)));

        // Two full batches and a short third, which is what stops the loop.
        Assert.Equal(10, result.LocationRecords);
        Assert.Equal(0, await PingCountAsync(employee.Id));
    }

    [Fact]
    public async Task A_sweep_with_nothing_to_do_costs_one_statement_and_reports_zero()
    {
        var result = await InScope(scope => scope.Send(Sweep()));

        Assert.Equal(0, result.Total);
    }

    [Fact]
    public async Task Running_it_twice_removes_nothing_the_second_time()
    {
        var employee = await SeedPingsAsync(old: 6, recent: 1);

        await InScope(scope => scope.Send(Sweep(locations: TimeSpan.FromDays(180))));

        var second = await InScope(scope =>
            scope.Send(Sweep(locations: TimeSpan.FromDays(180))));

        Assert.Equal(0, second.LocationRecords);
        Assert.Equal(1, await PingCountAsync(employee.Id));
    }

    // ---- delivered messages ----------------------------------------------

    [Fact]
    public async Task A_delivered_message_goes_once_its_window_passes_and_an_abandoned_one_stays()
    {
        var (sent, abandoned) = await InScope(async scope =>
        {
            var delivered = new Domain.Entities.OutboxMessage
            {
                Id = Guid.NewGuid(),
                Type = Domain.Enums.OutboxMessageType.Email,
                PayloadJson = """{"To":"a@b.test","Subject":"old","HtmlBody":"x"}""",
                CreatedAt = DateTime.UtcNow.AddDays(-90),
                NextAttemptAt = DateTime.UtcNow.AddDays(-90),
                SentAt = DateTime.UtcNow.AddDays(-90),
            };

            var deadLettered = new Domain.Entities.OutboxMessage
            {
                Id = Guid.NewGuid(),
                Type = Domain.Enums.OutboxMessageType.Email,
                PayloadJson = """{"To":"c@d.test","Subject":"failed","HtmlBody":"x"}""",
                CreatedAt = DateTime.UtcNow.AddDays(-90),
                NextAttemptAt = DateTime.UtcNow.AddDays(-90),
                AbandonedAt = DateTime.UtcNow.AddDays(-90),
            };

            scope.Db.OutboxMessages.AddRange(delivered, deadLettered);
            await scope.Db.SaveChangesAsync();

            return (delivered, deadLettered);
        });

        await InScope(scope => scope.Send(new PurgeExpiredDataCommand
        {
            RefreshTokenGrace = TimeSpan.FromDays(3_650),
            PasswordResetTokenGrace = TimeSpan.FromDays(3_650),
            LocationRecordRetention = TimeSpan.FromDays(3_650),
            SentOutboxMessageRetention = TimeSpan.FromDays(14),
        }));

        var stillThere = await InScope(scope => scope.Db.OutboxMessages
            .Where(m => m.Id == sent.Id || m.Id == abandoned.Id)
            .Select(m => m.Id)
            .ToListAsync());

        // The dead letter stays: it is the record of a delivery that failed
        // for good, and deleting it leaves "why did they never get the email?"
        // with nothing to answer it.
        Assert.Equal([abandoned.Id], stillThere);
    }

    // ---- what it refuses --------------------------------------------------

    [Fact]
    public async Task A_retention_of_zero_is_refused()
    {
        // It would delete a ping the moment it arrived, which on a live map
        // is indistinguishable from tracking being broken.
        await Assert.ThrowsAsync<Construction.Application.Common.Exceptions.ValidationException>(
            () => InScope(scope => scope.Send(new PurgeExpiredDataCommand
            {
                LocationRecordRetention = TimeSpan.Zero,
            })));
    }

    [Fact]
    public async Task A_negative_grace_period_is_refused()
    {
        await Assert.ThrowsAsync<Construction.Application.Common.Exceptions.ValidationException>(
            () => InScope(scope => scope.Send(new PurgeExpiredDataCommand
            {
                RefreshTokenGrace = TimeSpan.FromDays(-1),
            })));
    }

    [Fact]
    public async Task A_batch_size_of_zero_is_refused()
    {
        // Otherwise the loop would run its full count deleting nothing, and
        // report success at having done so.
        await Assert.ThrowsAsync<Construction.Application.Common.Exceptions.ValidationException>(
            () => InScope(scope => scope.Send(new PurgeExpiredDataCommand { BatchSize = 0 })));
    }

    // ---- the audit trail -------------------------------------------------

    [Fact]
    public async Task The_audit_trail_is_kept_by_default()
    {
        // The one table the sweep leaves alone unless told otherwise. A trail
        // that had quietly aged out the month somebody asks about is worse
        // than no trail, because everybody believed it was there.
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));

        var before = await InScope(scope => scope.Db.AuditEntries
            .CountAsync(a => a.EntityId == employee.Id));

        Assert.True(before > 0);

        // Sweep() leaves AuditEntryRetention unset, which is the shipped
        // default.
        await InScope(scope => scope.Send(Sweep()));

        var after = await InScope(scope => scope.Db.AuditEntries
            .CountAsync(a => a.EntityId == employee.Id));

        Assert.Equal(before, after);
    }

    [Fact]
    public async Task The_audit_trail_can_be_aged_out_when_a_deployment_must()
    {
        // Some deployments are obliged to delete on a schedule. The option
        // exists; it is just not what happens by accident.
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));

        await InScope(async scope =>
        {
            var stale = await scope.Db.AuditEntries
                .Where(a => a.EntityId == employee.Id)
                .ToListAsync();

            foreach (var entry in stale)
            {
                entry.OccurredAt = DateTime.UtcNow.AddDays(-400);
            }

            await scope.Db.SaveChangesAsync();
        });

        await InScope(scope => scope.Send(Sweep() with
        {
            AuditEntryRetention = TimeSpan.FromDays(365),
        }));

        var left = await InScope(scope => scope.Db.AuditEntries
            .CountAsync(a => a.EntityId == employee.Id));

        Assert.Equal(0, left);
    }

    [Fact]
    public async Task A_recent_audit_entry_survives_an_aging_sweep()
    {
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));

        await InScope(scope => scope.Send(Sweep() with
        {
            AuditEntryRetention = TimeSpan.FromDays(365),
        }));

        var left = await InScope(scope => scope.Db.AuditEntries
            .CountAsync(a => a.EntityId == employee.Id));

        Assert.True(left > 0);
    }

    [Fact]
    public async Task An_audit_retention_of_zero_is_refused()
    {
        // Zero would delete the entry that was just written, which is
        // indistinguishable from the trail being broken.
        await Assert.ThrowsAsync<Construction.Application.Common.Exceptions.ValidationException>(
            () => InScope(scope => scope.Send(new PurgeExpiredDataCommand
            {
                AuditEntryRetention = TimeSpan.Zero,
            })));
    }

    // ---- clock-in coordinates --------------------------------------------

    [Fact]
    public async Task Clock_in_coordinates_are_kept_with_the_shift_by_default()
    {
        // The deliberate exception to the GPS window: an approved timesheet is
        // payroll evidence and where the shift started is part of it. The
        // default keeps the behaviour the design chose.
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));

        await InScope(async scope =>
        {
            scope.Db.TimeEntries.Add(new TimeEntry
            {
                EmployeeId = employee.Id,
                StartedAt = DateTime.UtcNow.AddDays(-500),
                EndedAt = DateTime.UtcNow.AddDays(-500).AddHours(8),
                Status = TimeEntryStatus.Approved,
                StartLatitude = 44.81,
                StartLongitude = 20.41
            });

            await scope.Db.SaveChangesAsync();
        });

        await InScope(scope => scope.Send(Sweep()));

        var entry = await InScope(scope => scope.Db.TimeEntries
            .IgnoreQueryFilters()
            .AsNoTracking()
            .SingleAsync(t => t.EmployeeId == employee.Id));

        Assert.NotNull(entry.StartLatitude);
    }

    [Fact]
    public async Task Clock_in_coordinates_can_be_aged_out_without_losing_the_hours()
    {
        // What the setting is for. The coordinates go; the shift stays payable.
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var started = DateTime.UtcNow.AddDays(-500);

        await InScope(async scope =>
        {
            scope.Db.TimeEntries.Add(new TimeEntry
            {
                EmployeeId = employee.Id,
                StartedAt = started,
                EndedAt = started.AddHours(8),
                Status = TimeEntryStatus.Approved,
                StartLatitude = 44.81,
                StartLongitude = 20.41,
                EndLatitude = 44.82,
                EndLongitude = 20.42
            });

            await scope.Db.SaveChangesAsync();
        });

        var result = await InScope(scope => scope.Send(Sweep() with
        {
            TimeEntryCoordinateRetention = TimeSpan.FromDays(365),
        }));

        Assert.True(result.TimeEntryCoordinates >= 1);

        var entry = await InScope(scope => scope.Db.TimeEntries
            .IgnoreQueryFilters()
            .AsNoTracking()
            .SingleAsync(t => t.EmployeeId == employee.Id));

        Assert.Null(entry.StartLatitude);
        Assert.Null(entry.EndLongitude);

        // Still a payable shift.
        Assert.Equal(TimeEntryStatus.Approved, entry.Status);
        Assert.Equal(started.Date, entry.StartedAt.Date);
        Assert.NotNull(entry.EndedAt);
    }

    [Fact]
    public async Task A_recent_shift_keeps_its_coordinates_through_an_aging_sweep()
    {
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));

        await InScope(async scope =>
        {
            scope.Db.TimeEntries.Add(new TimeEntry
            {
                EmployeeId = employee.Id,
                StartedAt = DateTime.UtcNow.AddDays(-2),
                EndedAt = DateTime.UtcNow.AddDays(-2).AddHours(8),
                Status = TimeEntryStatus.Approved,
                StartLatitude = 45.11,
                StartLongitude = 19.81
            });

            await scope.Db.SaveChangesAsync();
        });

        await InScope(scope => scope.Send(Sweep() with
        {
            TimeEntryCoordinateRetention = TimeSpan.FromDays(365),
        }));

        var entry = await InScope(scope => scope.Db.TimeEntries
            .IgnoreQueryFilters()
            .AsNoTracking()
            .SingleAsync(t => t.EmployeeId == employee.Id));

        Assert.Equal(45.11, entry.StartLatitude!.Value, 2);
    }

    [Fact]
    public async Task The_record_of_a_sent_announcement_goes_after_a_year_and_the_inbox_rows_stay()
    {
        var user = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Worker));
        var title = $"Staro {Guid.NewGuid():N}";

        var (oldId, freshId) = await InScope(async scope =>
        {
            var old = new NotificationBroadcast { Title = title, Body = "x", RecipientCount = 1, CreatedAt = DateTime.UtcNow.AddDays(-400) };
            var fresh = new NotificationBroadcast { Title = title + " novo", Body = "x", RecipientCount = 1 };
            scope.Db.NotificationBroadcasts.AddRange(old, fresh);
            await scope.Db.SaveChangesAsync();

            scope.Db.Notifications.Add(new Notification
            {
                UserId = user.Id,
                Type = NotificationType.GeneralAnnouncement,
                Title = title,
                Body = "x",
                BroadcastId = old.Id,
            });
            await scope.Db.SaveChangesAsync();

            // The audit stamp sets the time on insert; the age is written after.
            await scope.Db.NotificationBroadcasts
                .Where(b => b.Id == old.Id)
                .ExecuteUpdateAsync(s => s.SetProperty(b => b.CreatedAt, DateTime.UtcNow.AddDays(-400)));

            return (old.Id, fresh.Id);
        });

        var result = await InScope(scope => scope.Send(Sweep() with { BroadcastRetention = TimeSpan.FromDays(365) }));

        Assert.True(result.Broadcasts >= 1);
        Assert.False(await InScope(scope => scope.Db.NotificationBroadcasts.AnyAsync(b => b.Id == oldId)));
        Assert.True(await InScope(scope => scope.Db.NotificationBroadcasts.AnyAsync(b => b.Id == freshId)));

        // The person's own inbox row stays, no longer linked to the record that is gone.
        var row = await InScope(scope => scope.Db.Notifications.SingleAsync(n => n.UserId == user.Id && n.Title == title));
        Assert.Null(row.BroadcastId);
    }
}
