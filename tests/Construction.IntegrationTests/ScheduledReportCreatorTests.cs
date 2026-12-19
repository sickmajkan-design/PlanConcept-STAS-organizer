using Construction.Application.Features.ScheduledReports.Commands.SendScheduledReports;
using Construction.Domain.Entities;
using Construction.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Construction.IntegrationTests;

/// <summary>A scheduled report runs as the person who set it up, so it stops when their account is switched off.</summary>
[Collection(DatabaseCollection.Name)]
public class ScheduledReportCreatorTests : IntegrationTestBase
{
    public ScheduledReportCreatorTests(DatabaseFixture fixture) : base(fixture)
    {
    }

    private async Task<int> MailsAfterRunAsync(bool creatorActive)
    {
        var creator = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Admin));
        var recipient = $"report-{Guid.NewGuid():N}@example.test";

        await InScope(async scope =>
        {
            scope.Db.ScheduledReportSubscriptions.Add(new ScheduledReportSubscription
            {
                CreatedByUserId = creator.Id,
                RecipientEmail = recipient,
                ReportType = ScheduledReportType.Absences,
                Cadence = ScheduledReportCadence.Weekly,
                DayOfWeek = DayOfWeek.Monday,
                NextRunAtUtc = DateTime.UtcNow.AddMinutes(-5),
            });
            await scope.Db.SaveChangesAsync();
        });

        if (!creatorActive)
        {
            await InScope(scope => scope.Db.Users.Where(u => u.Id == creator.Id)
                .ExecuteUpdateAsync(u => u.SetProperty(x => x.IsActive, false)));
        }

        await InScope(scope => scope.Send(new SendScheduledReportsCommand()));

        // The payload column is jsonb, which cannot be searched with LIKE, so the rows are read and searched here.
        var payloads = await InScope(scope => scope.Db.OutboxMessages.AsNoTracking().Select(m => m.PayloadJson).ToListAsync());

        return payloads.Count(p => p.Contains(recipient));
    }

    [Fact]
    public async Task A_report_is_sent_while_the_account_that_set_it_up_is_active()
    {
        Assert.Equal(1, await MailsAfterRunAsync(creatorActive: true));
    }

    [Fact]
    public async Task A_report_is_not_sent_once_that_account_is_switched_off()
    {
        Assert.Equal(0, await MailsAfterRunAsync(creatorActive: false));
    }
}
