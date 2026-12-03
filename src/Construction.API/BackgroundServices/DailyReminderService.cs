using System.Diagnostics;
using Construction.API.Observability;
using Construction.Application.Features.Attachments.Commands.SendExpiryReminders;
using Construction.Application.Features.Accommodations.Reminders;
using Construction.Application.Features.Attachments.Commands.SendRetentionEndedReminders;
using Construction.Application.Features.DocumentRequests.Commands.SendDocumentRequestReminders;
using Construction.Application.Features.Recurring;
using Construction.Application.Features.SystemStatus;
using Construction.Application.Features.ScheduledReports.Commands.SendScheduledReports;
using Construction.Application.Features.TimeEntries.Commands.AutoCloseStaleShifts;
using Construction.Application.Features.VehicleFines;
using Construction.Application.Features.VehicleTolls.Commands.SendVehicleTollExpiryReminders;
using Construction.Application.Features.Vehicles.Commands.SendVehicleDateReminders;
using Construction.Application.Features.WeeklySiteReports.Commands.SendWeeklyReportReminders;
using Construction.Application.Features.WorkItems.Commands.SendDueReminders;
using MediatR;

namespace Construction.API.BackgroundServices;

/// <summary>
/// Runs the daily reminder sweeps: documents about to lapse, work about to
/// fall due, shifts nobody clocked out of, and any scheduled report due to
/// go out.
/// </summary>
/// <remarks>
/// A hosted service rather than a scheduling library. The product has exactly
/// one recurring job, and a job framework brings a database schema, a
/// dashboard and an operational surface to run it — all of which would be more
/// to maintain than the job itself.
///
/// Two instances of the API both run this, which is fine:
/// <see cref="SendExpiryRemindersCommand"/> claims each (document, admin)
/// pair with an insert against a unique index before notifying, so a
/// duplicate run finds the claim already taken rather than telling anyone
/// twice.
/// </remarks>
public class DailyReminderService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromHours(24);

    /// <summary>
    /// How often the weekly-report reminder looks. It is due on a Tuesday morning, which a sweep that runs once
    /// every 24 hours from whenever the server last started cannot promise; the hourly look finds the claim of an
    /// earlier one already taken and sends nothing twice.
    /// </summary>
    private static readonly TimeSpan WeeklyReportInterval = TimeSpan.FromHours(1);

    /// <summary>
    /// Delay before the first sweep, so startup is not competing with
    /// migrations and the first requests for a connection.
    /// </summary>
    private static readonly TimeSpan StartupDelay = TimeSpan.FromMinutes(2);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly JobMetrics _metrics;
    private readonly ILogger<DailyReminderService> _logger;

    public DailyReminderService(
        IServiceScopeFactory scopeFactory,
        JobMetrics metrics,
        ILogger<DailyReminderService> logger)
    {
        _scopeFactory = scopeFactory;
        _metrics = metrics;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(StartupDelay, stoppingToken);

            await Task.WhenAll(RunDailyAsync(stoppingToken), RunWeeklyReportRemindersAsync(stoppingToken));
        }
        catch (OperationCanceledException)
        {
            // Shutdown, not a failure.
        }
    }

    private async Task RunDailyAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);

        do
        {
            await RunOnceAsync(stoppingToken);
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task RunWeeklyReportRemindersAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(WeeklyReportInterval);

        do
        {
            await CloseStaleShiftsAsync(stoppingToken);

            try
            {
                using var scope = _scopeFactory.CreateScope();

                var mediator = scope.ServiceProvider.GetRequiredService<ISender>();

                var sent = await mediator.Send(new SendWeeklyReportRemindersCommand(), stoppingToken);

                _metrics.RemindersSent("weekly-report-due", sent);

                if (sent > 0)
                {
                    _logger.LogInformation("Sent {Count} weekly-report reminder(s).", sent);
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                _metrics.JobFailed("weekly-report-reminders");
                _logger.LogError(exception, "The weekly-report reminder sweep failed; the next hour will retry it.");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    // Hourly: a shift becomes stale by its age, and until it is closed its owner cannot clock in again.
    private async Task CloseStaleShiftsAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();

            var closed = await scope.ServiceProvider.GetRequiredService<ISender>()
                .Send(new AutoCloseStaleShiftsCommand(), cancellationToken);

            _metrics.RemindersSent("shift-auto-close", closed);

            if (closed > 0)
            {
                _logger.LogInformation("Auto-closed {Count} shift(s) nobody clocked out of.", closed);
            }
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            _metrics.JobFailed("shift-auto-close");
            _logger.LogError(exception, "Closing stale shifts failed; the next hour will retry it.");
        }
    }

    private async Task RunOnceAsync(CancellationToken cancellationToken)
    {
        var started = Stopwatch.GetTimestamp();

        try
        {
            using var scope = _scopeFactory.CreateScope();

            var mediator = scope.ServiceProvider.GetRequiredService<ISender>();

            var diskWarnings = await mediator.Send(new SendDiskSpaceWarningCommand(), cancellationToken);

            if (diskWarnings > 0)
            {
                _logger.LogWarning("Told {Count} Super Admin(s) that the disk is running out.", diskWarnings);
            }

            var documents = await mediator.Send(
                new SendExpiryRemindersCommand(), cancellationToken);

            _metrics.RemindersSent("document-expiry", documents);

            if (documents > 0)
            {
                _logger.LogInformation(
                    "Sent expiry reminders for {Count} document(s).", documents);
            }

            var retentionEnded = await mediator.Send(
                new SendRetentionEndedRemindersCommand(), cancellationToken);

            _metrics.RemindersSent("document-retention-ended", retentionEnded);

            if (retentionEnded > 0)
            {
                _logger.LogInformation(
                    "Sent retention-ended reminders for {Count} document(s).", retentionEnded);
            }

            var requestDeadlines = await mediator.Send(
                new SendDocumentRequestRemindersCommand(), cancellationToken);

            _metrics.RemindersSent("document-request-deadline", requestDeadlines);

            if (requestDeadlines > 0)
            {
                _logger.LogInformation(
                    "Sent deadline reminders for {Count} document request(s).", requestDeadlines);
            }

            var contracts = await mediator.Send(
                new SendContractExpiryRemindersCommand(), cancellationToken);

            _metrics.RemindersSent("housing-contract-expiry", contracts);

            var vehicleTolls = await mediator.Send(
                new SendVehicleTollExpiryRemindersCommand(), cancellationToken);

            _metrics.RemindersSent("vehicle-toll-expiry", vehicleTolls);

            if (vehicleTolls > 0)
            {
                _logger.LogInformation(
                    "Sent expiry reminders for {Count} vehicle toll(s).", vehicleTolls);
            }

            var vehicleDates = await mediator.Send(
                new SendVehicleDateRemindersCommand(), cancellationToken);

            _metrics.RemindersSent("vehicle-date", vehicleDates);

            if (vehicleDates > 0)
            {
                _logger.LogInformation(
                    "Sent reminders for {Count} vehicle date(s).", vehicleDates);
            }

            var vehicleFines = await mediator.Send(
                new SendVehicleFineRemindersCommand(), cancellationToken);

            _metrics.RemindersSent("vehicle-fine", vehicleFines);

            if (vehicleFines > 0)
            {
                _logger.LogInformation(
                    "Sent reminders for {Count} vehicle fine(s).", vehicleFines);
            }

            var work = await mediator.Send(
                new SendDueRemindersCommand(), cancellationToken);

            _metrics.RemindersSent("work-item-due", work);

            if (work > 0)
            {
                _logger.LogInformation(
                    "Sent deadline reminders for {Count} work item(s).", work);
            }

            // The costs that come back on their own are entered by the same daily pass. A second instance
            // running at the same moment finds each period taken by the unique index.
            var recurring = await mediator.Send(
                new GenerateDueRecurringExpensesCommand(), cancellationToken);

            _metrics.RemindersSent("recurring-expenses", recurring);

            if (recurring > 0)
            {
                _logger.LogInformation(
                    "Made {Count} entr(y/ies) of the book from recurring costs.", recurring);
            }

            var reports = await mediator.Send(
                new SendScheduledReportsCommand(), cancellationToken);

            _metrics.RemindersSent("scheduled-reports", reports);

            if (reports > 0)
            {
                _logger.LogInformation(
                    "Queued {Count} scheduled report(s).", reports);
            }

        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            // A failed sweep must not take the host down with it — the rows
            // are still there and tomorrow's run will find them, because
            // nothing that was not sent got marked as sent.
            _metrics.JobFailed("reminders");

            _logger.LogError(
                exception, "The daily reminder sweep failed; it will run again.");
        }
        finally
        {
            _metrics.JobFinished("reminders", Stopwatch.GetElapsedTime(started));
        }
    }
}
