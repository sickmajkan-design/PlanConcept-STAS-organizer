using Construction.Application.Features.Attachments.Commands.DeleteAttachments;
using Construction.Application.Features.SystemStatus;
using Construction.Application.Features.Users.Commands.SetUserPassword;
using Construction.Domain.Entities;
using Construction.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Construction.IntegrationTests;

/// <summary>
/// What an investigation needs is on record (who set whose password, who changed whose rights), and the Super Admins
/// are told about it without having to look.
/// </summary>
[Collection(DatabaseCollection.Name)]
public class SecurityTrailTests : IntegrationTestBase, IAsyncLifetime
{
    private const string RightsTitle = "Promjena prava ili lozinke na nalogu";
    private const string DeniedTitle = "Više odbijenih pokušaja";

    public SecurityTrailTests(DatabaseFixture fixture) : base(fixture)
    {
    }

    public Task InitializeAsync() => Task.CompletedTask;

    /// <summary>A notice mails every Super Admin the shared database holds; left queued, they would crowd out the outbox tests.</summary>
    public Task DisposeAsync() => InScope(scope => scope.Db.OutboxMessages.Where(m => m.SentAt == null).ExecuteDeleteAsync());

    private Task<List<string>> NoticesAsync(Guid userId, string title) =>
        InScope(scope => scope.Db.Notifications.Where(n => n.UserId == userId && n.Title == title).Select(n => n.Body).ToListAsync());

    [Fact]
    public async Task A_password_set_for_somebody_else_is_on_record_and_announced_once()
    {
        var owner = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.SuperAdmin));
        var subject = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Worker));

        await InScope(scope =>
        {
            scope.CurrentUser.SignInAs(owner.Id, owner.Role, null, owner.Email);
            return scope.Send(new SetUserPasswordCommand { Id = subject.Id, NewPassword = "Replaced1234!" });
        });

        var entry = await InScope(scope => scope.Db.AuditEntries.AsNoTracking()
            .SingleAsync(a => a.EntityId == subject.Id && a.Action == AuditAction.Updated));
        Assert.Equal(owner.Id, entry.UserId);
        Assert.Contains("PassChangedAt", entry.ChangesJson);
        Assert.DoesNotContain("Replaced1234!", entry.ChangesJson);

        await InScope(scope => scope.Send(new SendSecurityAlertsCommand()));
        await InScope(scope => scope.Send(new SendSecurityAlertsCommand()));

        var notice = Assert.Single(await NoticesAsync(owner.Id, RightsTitle));
        Assert.Contains(subject.Email, notice);
        Assert.Contains("postavljena lozinka", notice);
    }

    [Fact]
    public async Task Ten_refusals_in_ten_minutes_are_announced_once_and_nine_are_not()
    {
        var owner = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.SuperAdmin));
        var prober = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Worker));

        Task RefuseAsync(int count) => InScope(async scope =>
        {
            scope.Db.DeniedRequests.AddRange(Enumerable.Range(0, count).Select(i => new DeniedRequest
            {
                UserId = prober.Id, OccurredAt = DateTime.UtcNow.AddSeconds(-i), Method = "GET", Route = "book/entries",
            }));
            await scope.Db.SaveChangesAsync();
        });

        await RefuseAsync(9);
        await InScope(scope => scope.Send(new SendSecurityAlertsCommand()));
        Assert.Empty(await NoticesAsync(owner.Id, DeniedTitle));

        await RefuseAsync(1);
        await InScope(scope => scope.Send(new SendSecurityAlertsCommand()));
        await InScope(scope => scope.Send(new SendSecurityAlertsCommand()));

        Assert.Contains(prober.Email, Assert.Single(await NoticesAsync(owner.Id, DeniedTitle)));
    }

    [Fact]
    public async Task A_document_removed_in_bulk_leaves_its_name_in_the_trail()
    {
        var admin = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.SuperAdmin));
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var id = Guid.NewGuid();

        await InScope(async scope =>
        {
            scope.Db.Attachments.Add(new Attachment
            {
                Id = id, EmployeeId = employee.Id, FileName = "ugovor.pdf", ContentType = "application/pdf",
                SizeBytes = 1, StorageKey = $"test/{id}", Category = AttachmentCategory.Contract,
            });
            await scope.Db.SaveChangesAsync();
        });

        await InScope(scope =>
        {
            scope.CurrentUser.SignInAs(admin.Id, admin.Role, null, admin.Email);
            return scope.Send(new DeleteAttachmentsCommand { Ids = [id] });
        });

        var entry = await InScope(scope => scope.Db.AuditEntries.AsNoTracking()
            .SingleAsync(a => a.EntityId == id && a.Action == AuditAction.Deleted));
        Assert.Equal(admin.Id, entry.UserId);
        Assert.Contains("ugovor.pdf", entry.ChangesJson);
    }
}
