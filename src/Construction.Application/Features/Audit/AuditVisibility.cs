using Construction.Application.Common.Interfaces;
using Construction.Application.Features.Audit.Models;
using Construction.Application.Features.Finance;
using Construction.Domain.Entities;
using Construction.Domain.Enums;

namespace Construction.Application.Features.Audit;

/// <summary>
/// The history must not show what the record itself would not. The ledger and the book keep their own doors, so
/// their entries are left out whole; everywhere else the entry stays (who changed what, when) and the amounts in it
/// are blanked for a caller without the finance right.
/// </summary>
public static class AuditVisibility
{
    public const string Hidden = "•••";

    private static readonly string[] SuperAdminOnly =
    [
        nameof(Ledger), nameof(LedgerCell), nameof(LedgerColumn), nameof(LedgerRow), nameof(LedgerSection),
        nameof(LedgerSummaryBox), nameof(SignedTimesheet)
    ];

    private static readonly string[] BookOnly =
    [
        nameof(BookEntry), nameof(BookCategory), nameof(BookCategoryRule), nameof(BookImportBatch)
    ];

    // A new money field has to end in one of these; AuditVisibilityTests fails on a decimal it cannot place.
    private static readonly string[] MoneyEndings = ["Rate", "Amount", "Price", "Value", "Budget", "Total", "Cost"];

    public static bool IsMoneyField(string name) =>
        MoneyEndings.Any(e => name.EndsWith(e, StringComparison.OrdinalIgnoreCase));

    /// <summary>The entity names this caller gets no entries for.</summary>
    public static async Task<IReadOnlyList<string>> ClosedEntitiesAsync(
        IApplicationDbContext context, ICurrentUserService user, CancellationToken cancellationToken)
    {
        var closed = new List<string>();

        if (user.Role != UserRole.SuperAdmin)
        {
            closed.AddRange(SuperAdminOnly);
        }

        if (!await Book.BookRules.HasAccessAsync(context, user, cancellationToken))
        {
            closed.AddRange(BookOnly);
        }

        return closed;
    }

    public static async Task HideAmountsAsync(
        IEnumerable<AuditEntryDto> entries, IApplicationDbContext context, ICurrentUserService user, CancellationToken cancellationToken)
    {
        if (await FinanceRules.HasFullAsync(context, user, cancellationToken))
        {
            return;
        }

        foreach (var entry in entries)
        {
            entry.Changes = entry.Changes.ToDictionary(
                change => change.Key,
                change => IsMoneyField(change.Key)
                    ? new AuditChangeDto
                    {
                        From = change.Value.From is null ? null : Hidden,
                        To = change.Value.To is null ? null : Hidden
                    }
                    : change.Value);
        }
    }
}
