using Construction.Application.Common;
using Construction.Application.Common.Exceptions;
using Construction.Application.Common.Interfaces;
using Construction.Application.Features.WorkItems.Models;
using Construction.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Features.WorkItems.Queries.GetWorkItemById;

public record GetWorkItemByIdQuery(Guid Id) : IRequest<WorkItemDto>;

public class GetWorkItemByIdQueryHandler : IRequestHandler<GetWorkItemByIdQuery, WorkItemDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public GetWorkItemByIdQueryHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService,
        IDateTimeProvider dateTimeProvider)
    {
        _context = context;
        _currentUserService = currentUserService;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<WorkItemDto> Handle(
        GetWorkItemByIdQuery request,
        CancellationToken cancellationToken)
    {
        var query = _context.WorkItems
            .AsNoTracking()
            .Where(w => w.Id == request.Id);

        // Narrowed before reading rather than checked after: a 404 for someone
        // else's item says nothing about whether it exists.
        if (WorkItemRules.IsRestrictedToOwnItems(_currentUserService.Role))
        {
            var ownEmployeeId = _currentUserService.EmployeeId;

            query = query.Where(w =>
                ownEmployeeId != null && w.AssignedEmployeeId == ownEmployeeId);
        }

        var ownProjects = await SiteScope.OwnProjectIdsAsync(
            _context,
            _currentUserService,
            _dateTimeProvider.Today,
            cancellationToken);

        if (ownProjects is not null)
        {
            var self = _currentUserService.EmployeeId;

            query = query.Where(w =>
                (w.ProjectId != null && ownProjects.Contains(w.ProjectId.Value))
                || (self != null && w.AssignedEmployeeId == self));
        }

        return await query
            .Select(WorkItemMapping.Projection)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw (await _context.WorkItems.AnyAsync(x => x.Id == request.Id, cancellationToken)
                ? new HiddenRecordException(nameof(WorkItem), request.Id)
                : new NotFoundException(nameof(WorkItem), request.Id));
    }
}
