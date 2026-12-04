using Construction.Application.Features.Finance;
using Construction.Application.Common;
using Construction.Application.Common.Exceptions;
using Construction.Application.Common.Interfaces;
using Construction.Application.Features.Costs;
using Construction.Application.Features.Projects.Models;
using Construction.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Features.Projects.Queries.GetProjectById;

public record GetProjectByIdQuery(Guid Id) : IRequest<ProjectDetailDto>;

public class GetProjectByIdQueryHandler : IRequestHandler<GetProjectByIdQuery, ProjectDetailDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public GetProjectByIdQueryHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService,
        IDateTimeProvider dateTimeProvider)
    {
        _context = context;
        _currentUserService = currentUserService;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<ProjectDetailDto> Handle(
        GetProjectByIdQuery request,
        CancellationToken cancellationToken)
    {
        // Not found rather than forbidden: a foreman or project manager is not told that a site
        // they are not posted to exists.
        var ownProjects = await SiteScope.OwnProjectIdsAsync(
            _context,
            _currentUserService,
            _dateTimeProvider.Today,
            cancellationToken);

        var project = ownProjects is not null && !ownProjects.Contains(request.Id)
            ? null
            : await _context.Projects
                .AsNoTracking()
                .Where(p => p.Id == request.Id)
                .Select(ProjectDetailMapping.Projection)
                .FirstOrDefaultAsync(cancellationToken);

        if (ownProjects is not null && !ownProjects.Contains(request.Id))
        {
            throw new HiddenRecordException(nameof(Project), request.Id);
        }

        if (project is null)
        {
            throw new NotFoundException(nameof(Project), request.Id);
        }

        if (!await FinanceRules.HasFullAsync(_context, _currentUserService, cancellationToken))
        {
            project.ContractValue = null;
            project.ClientHourlyRate = null;
        }

        // Pay is withheld from a role the API does not show it to — a
        // foreman still sees how long each posting ran, just not its cost.
        var includesPay = await FinanceRules.CanSeePayAsync(_context, _currentUserService, cancellationToken);
        var today = _dateTimeProvider.Today;

        // See the matching note in GetEmployeeByIdQueryHandler: a posting
        // with a planned future end date lands in PastEmployees by the
        // projection's coarse split and belongs back in Employees until that
        // date actually arrives.
        var notYetEnded = project.PastEmployees.Where(m => m.EndDate > today).ToList();
        if (notYetEnded.Count > 0)
        {
            project.Employees = project.Employees.Concat(notYetEnded).ToList();
            project.PastEmployees = project.PastEmployees.Except(notYetEnded).ToList();
        }

        var entriesByEmployee = (await _context.FinanceEntries
            .AsNoTracking()
            .Where(f => f.ProjectId == request.Id)
            .Select(f => new
            {
                f.EmployeeId,
                Entry = new AssignmentPaySummary.Entry(f.OccurredOn, f.Kind, f.Amount, f.HoursWorked)
            })
            .ToListAsync(cancellationToken))
            .ToLookup(x => x.EmployeeId, x => x.Entry);

        void ApplyPay(ProjectEmployeeDto member)
        {
            var totals = AssignmentPaySummary.For(
                entriesByEmployee[member.EmployeeId],
                member.StartDate,
                member.EndDate ?? today);

            member.WorkedHours = totals.Hours;
            member.WorkedDays = totals.Days;
            member.TotalPay = includesPay ? totals.Amount : null;
        }

        foreach (var member in project.Employees.Concat(project.PastEmployees))
        {
            ApplyPay(member);
        }

        return project;
    }
}
