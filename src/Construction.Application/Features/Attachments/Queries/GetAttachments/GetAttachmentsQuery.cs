using Construction.Application.Common.Exceptions;
using Construction.Application.Common.Interfaces;
using Construction.Application.Features.Attachments.Models;
using Construction.Domain.Entities;
using Construction.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Features.Attachments.Queries.GetAttachments;

/// <summary>Files attached to one record.</summary>
/// <remarks>
/// Not paged. A record's documents are counted in single digits, and paging a
/// list that short costs a second request to learn there is no second page.
/// </remarks>
public record GetAttachmentsQuery : IRequest<IReadOnlyList<AttachmentDto>>
{
    public AttachmentOwnerType OwnerType { get; init; }

    public Guid OwnerId { get; init; }

    public AttachmentCategory? Category { get; init; }
}

public class GetAttachmentsQueryValidator : AbstractValidator<GetAttachmentsQuery>
{
    public GetAttachmentsQueryValidator()
    {
        RuleFor(x => x.OwnerType).IsInEnum();
        RuleFor(x => x.OwnerId).NotEmpty().WithMessage("An owner record is required.");
    }
}

public class GetAttachmentsQueryHandler
    : IRequestHandler<GetAttachmentsQuery, IReadOnlyList<AttachmentDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeProvider _clock;

    public GetAttachmentsQueryHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService,
        IDateTimeProvider clock)
    {
        _clock = clock;
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<IReadOnlyList<AttachmentDto>> Handle(
        GetAttachmentsQuery request,
        CancellationToken cancellationToken)
    {
        var isOwnRecord = request.OwnerType == AttachmentOwnerType.Employee
            && _currentUserService.EmployeeId == request.OwnerId;

        // The driver of a vehicle sees what the office shared on it.
        var isAssignedVehicle = request.OwnerType == AttachmentOwnerType.Vehicle
            && _currentUserService.EmployeeId is { } callerEmployeeId
            && await _context.Vehicles
                .AsNoTracking()
                .AnyAsync(
                    v => v.Id == request.OwnerId && v.AssignedEmployeeId == callerEmployeeId,
                    cancellationToken);

        // A worker who may photograph their own work item must be able to see
        // the photograph afterwards, or the upload is a write-only hole.
        var isOwnWorkItem = request.OwnerType == AttachmentOwnerType.WorkItem
            && await IsOwnWorkItemAsync(request.OwnerId, cancellationToken);

        // Whoever asked to be paid back must be able to see the receipt they attached.
        var isOwnRefund = request.OwnerType == AttachmentOwnerType.Refund
            && await IsOwnRefundAsync(request.OwnerId, cancellationToken);

        // An employee always reaches their own file; everyone else needs the
        // role for this kind of owner.
        var canReadByRole = AttachmentRules.CanRead(_currentUserService.Role, request.OwnerType);

        if (!isOwnRecord
            && !isAssignedVehicle
            && !isOwnWorkItem
            && !isOwnRefund
            && !canReadByRole)
        {
            throw new ForbiddenAccessException(
                "You may not view the files on this record.");
        }

        // A foreman or project manager reads the documents of their own sites only; "not found" says nothing about the others.
        var ownSites = await AttachmentSiteScope.OwnProjectsAsync(_context, _currentUserService, _clock, cancellationToken);
        if (!await AttachmentSiteScope.AllowsOwnerAsync(
                _context, ownSites, _currentUserService.EmployeeId, request.OwnerType, request.OwnerId, cancellationToken))
        {
            throw new HiddenRecordException(request.OwnerType.ToString(), request.OwnerId);
        }

        // The documents of the book are behind its own grant, on top of the role.
        if (request.OwnerType == AttachmentOwnerType.BookEntry)
        {
            await Book.BookRules.EnsureReadAsync(_context, _currentUserService, cancellationToken);
        }

        var query = _context.Attachments.AsNoTracking();

        // Exhaustive on purpose. This used to end in a `_` catch-all pointing
        // at ToolId, so an owner type the switch had not been taught returned
        // somebody else's files rather than none — a wrong answer instead of
        // an error, which is the harder kind to notice.
        query = request.OwnerType switch
        {
            AttachmentOwnerType.Employee => query.Where(a => a.EmployeeId == request.OwnerId),
            AttachmentOwnerType.Project => query.Where(a => a.ProjectId == request.OwnerId),
            AttachmentOwnerType.Vehicle => query.Where(a => a.VehicleId == request.OwnerId),
            AttachmentOwnerType.Tool => query.Where(a => a.ToolId == request.OwnerId),
            AttachmentOwnerType.WorkItem => query.Where(a => a.WorkItemId == request.OwnerId),
            AttachmentOwnerType.VehicleExpense =>
                query.Where(a => a.VehicleExpenseId == request.OwnerId),
            AttachmentOwnerType.MaterialMovement =>
                query.Where(a => a.MaterialMovementId == request.OwnerId),
            AttachmentOwnerType.EmployeeRate =>
                query.Where(a => a.EmployeeRateId == request.OwnerId),
            AttachmentOwnerType.FinanceEntry =>
                query.Where(a => a.FinanceEntryId == request.OwnerId),
            AttachmentOwnerType.ToolExpense =>
                query.Where(a => a.ToolExpenseId == request.OwnerId),
            AttachmentOwnerType.VehicleRentalRate =>
                query.Where(a => a.VehicleRentalRateId == request.OwnerId),
            AttachmentOwnerType.GeneralExpense =>
                query.Where(a => a.GeneralExpenseId == request.OwnerId),
            AttachmentOwnerType.Accommodation =>
                query.Where(a => a.AccommodationId == request.OwnerId),
            AttachmentOwnerType.AccommodationRate =>
                query.Where(a => a.AccommodationRateId == request.OwnerId),
            AttachmentOwnerType.ToolRentalRate =>
                query.Where(a => a.ToolRentalRateId == request.OwnerId),
            AttachmentOwnerType.Refund => query.Where(a => a.RefundId == request.OwnerId),
            AttachmentOwnerType.SignedTimesheet =>
                query.Where(a => a.SignedTimesheetId == request.OwnerId),
            AttachmentOwnerType.BookEntry =>
                query.Where(a => a.BookEntryId == request.OwnerId),
            _ => throw new ArgumentOutOfRangeException(
                nameof(request),
                request.OwnerType,
                "Unknown attachment owner type.")
        };

        // Reaching the record is not the same as reaching every file on it: someone who is only
        // here because it is their own card, or their own van, sees what was shared with them.
        if (!canReadByRole && (isOwnRecord || isAssignedVehicle) && !isOwnWorkItem && !isOwnRefund)
        {
            query = query.Where(a => a.SharedWithEmployee);
        }

        if (request.Category is { } category)
        {
            query = query.Where(a => a.Category == category);
        }

        query = await query.WithoutHiddenAsync(_context, _currentUserService, _clock, cancellationToken);

        return await query
            // Anything with a deadline first, soonest at the top, then the
            // rest newest-first. That puts a lapsed certificate where it is
            // seen rather than wherever its upload date happens to land.
            .OrderBy(a => a.ExpiresAt == null)
            .ThenBy(a => a.ExpiresAt)
            .ThenByDescending(a => a.CreatedAt)
            .Select(AttachmentMapping.Projection)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// True when the caller is a worker asking about their own work item.
    /// </summary>
    /// <remarks>
    /// Only consulted for workers: everyone above them already passes
    /// <see cref="AttachmentRules.CanRead"/> and this would be a needless
    /// query. A missing item answers false, so a guessed id is refused by the
    /// role check rather than by a lookup that would confirm it exists.
    /// </remarks>
    private async Task<bool> IsOwnRefundAsync(Guid id, CancellationToken cancellationToken)
    {
        var requestedBy = await _context.Refunds
            .AsNoTracking()
            .Where(r => r.Id == id)
            .Select(r => (Guid?)r.RequestedByUserId)
            .FirstOrDefaultAsync(cancellationToken);

        return requestedBy is not null
            && AttachmentRules.CanUseRefundFiles(_currentUserService.Role, _currentUserService.UserId, requestedBy.Value);
    }

    private async Task<bool> IsOwnWorkItemAsync(Guid id, CancellationToken cancellationToken)
    {
        if (_currentUserService.Role is not UserRole.Worker)
        {
            return false;
        }

        var owner = await _context.WorkItems
            .AsNoTracking()
            .Where(w => w.Id == id)
            .Select(w => new { w.CreatedByUserId, w.AssignedEmployeeId })
            .FirstOrDefaultAsync(cancellationToken);

        return owner is not null
            && AttachmentRules.CanUploadToWorkItem(
                UserRole.Worker,
                _currentUserService.UserId,
                _currentUserService.EmployeeId,
                owner.CreatedByUserId,
                owner.AssignedEmployeeId);
    }

}
