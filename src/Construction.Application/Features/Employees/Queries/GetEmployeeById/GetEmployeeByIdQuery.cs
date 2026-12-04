using Construction.Application.Features.Finance;
using Construction.Application.Common;
using Construction.Application.Common.Exceptions;
using Construction.Application.Common.Interfaces;
using Construction.Application.Features.Costs;
using Construction.Application.Features.Employees.Models;
using Construction.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Features.Employees.Queries.GetEmployeeById;

public record GetEmployeeByIdQuery(Guid Id) : IRequest<EmployeeDetailDto>;

public class GetEmployeeByIdQueryHandler : IRequestHandler<GetEmployeeByIdQuery, EmployeeDetailDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public GetEmployeeByIdQueryHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService,
        IDateTimeProvider dateTimeProvider)
    {
        _context = context;
        _currentUserService = currentUserService;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<EmployeeDetailDto> Handle(
        GetEmployeeByIdQuery request,
        CancellationToken cancellationToken)
    {
        // Not found rather than forbidden, as for a project: a foreman or project manager is not
        // told about people who are not on their sites.
        var scopeDay = _dateTimeProvider.Today;
        var ownProjects = await SiteScope.OwnProjectIdsAsync(
            _context, _currentUserService, scopeDay, cancellationToken);

        var candidates = _context.Employees.AsNoTracking().Where(e => e.Id == request.Id);

        if (ownProjects is not null)
        {
            var self = _currentUserService.EmployeeId;

            candidates = candidates.Where(e => e.Id == self
                || e.ProjectAssignments.Any(pa => ownProjects.Contains(pa.ProjectId)
                    && (pa.EndDate == null || pa.EndDate > scopeDay)));
        }

        var employee = await candidates
            .Select(EmployeeDetailMapping.Projection)
            .FirstOrDefaultAsync(cancellationToken);

        if (employee is null)
        {
            if (await _context.Employees.AnyAsync(e => e.Id == request.Id, cancellationToken))
            {
                throw new HiddenRecordException(nameof(Employee), request.Id);
            }

            throw new NotFoundException(nameof(Employee), request.Id);
        }

        // Pay is withheld from a role the API does not show it to, the same
        // as everywhere else money appears — the hours a posting ran still
        // show, just not what it cost.
        var includesPay = await FinanceRules.CanSeePayAsync(_context, _currentUserService, cancellationToken);
        var today = _dateTimeProvider.Today;

        // The projection's own split is coarse — "has an EndDate at all" —
        // because a static expression tree has no request-scoped "today" to
        // compare against. A posting the office gave a planned future end
        // date lands in PastProjects there even though it has not ended yet;
        // this puts it back where it belongs before either list reaches the
        // caller.
        var notYetEnded = employee.PastProjects.Where(p => p.EndDate > today).ToList();
        if (notYetEnded.Count > 0)
        {
            employee.Projects = employee.Projects.Concat(notYetEnded).ToList();
            employee.PastProjects = employee.PastProjects.Except(notYetEnded).ToList();
        }

        var entriesByProject = (await _context.FinanceEntries
            .AsNoTracking()
            .Where(f => f.EmployeeId == request.Id && f.ProjectId != null)
            .Select(f => new
            {
                ProjectId = f.ProjectId!.Value,
                Entry = new AssignmentPaySummary.Entry(f.OccurredOn, f.Kind, f.Amount, f.HoursWorked)
            })
            .ToListAsync(cancellationToken))
            .ToLookup(x => x.ProjectId, x => x.Entry);

        void ApplyPay(EmployeeProjectAssignmentDto assignment)
        {
            var totals = AssignmentPaySummary.For(
                entriesByProject[assignment.ProjectId],
                assignment.StartDate,
                assignment.EndDate ?? today);

            assignment.WorkedHours = totals.Hours;
            assignment.WorkedDays = totals.Days;
            assignment.TotalPay = includesPay ? totals.Amount : null;
        }

        foreach (var assignment in employee.Projects.Concat(employee.PastProjects))
        {
            ApplyPay(assignment);
        }

        return employee;
    }
}
