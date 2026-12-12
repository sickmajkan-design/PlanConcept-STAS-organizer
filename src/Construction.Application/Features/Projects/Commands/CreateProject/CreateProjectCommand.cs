using Construction.Application.Common.Exceptions;
using Construction.Application.Common.Interfaces;
using Construction.Application.Features.Finance;
using Construction.Application.Features.Projects.Models;
using Construction.Application.Features.PublicHolidays.Services;
using Construction.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Features.Projects.Commands.CreateProject;

public record CreateProjectCommand : ProjectCommandBase, IRequest<ProjectDto>;

public class CreateProjectCommandValidator : ProjectCommandBaseValidator<CreateProjectCommand>;

public class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, ProjectDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IHolidayAutoSyncService _holidaySync;
    private readonly ICurrentUserService _currentUserService;

    public CreateProjectCommandHandler(
        IApplicationDbContext context,
        IHolidayAutoSyncService holidaySync,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _holidaySync = holidaySync;
        _currentUserService = currentUserService;
    }

    public async Task<ProjectDto> Handle(
        CreateProjectCommand request,
        CancellationToken cancellationToken)
    {
        var customerId = request.CustomerId;
        var branchId = request.BranchId;
        var countryCode = request.CountryCode?.Trim().ToUpperInvariant();

        if (request.ParentProjectId is { } parentProjectId)
        {
            var parent = await _context.Projects
                .FirstOrDefaultAsync(p => p.Id == parentProjectId, cancellationToken)
                ?? throw new NotFoundException(nameof(Project), parentProjectId);

            if (parent.ParentProjectId is not null)
            {
                throw new ConflictException(
                    "A sub-project's parent must itself be a Main project.");
            }

            // Always the parent's, regardless of what was submitted — a
            // sub-project belongs to whichever customer and country its Main
            // project does: it is the same site, just a narrower scope of it.
            customerId = parent.CustomerId;
            branchId = parent.BranchId;
            countryCode = parent.CountryCode;
        }
        else if (request.CustomerId is { } requestedCustomerId)
        {
            var customerExists = await _context.Customers
                .AnyAsync(c => c.Id == requestedCustomerId, cancellationToken);

            if (!customerExists)
            {
                throw new NotFoundException(nameof(Customer), requestedCustomerId);
            }
        }

        if (branchId is { } requestedBranchId
            && !await _context.Branches.AnyAsync(b => b.Id == requestedBranchId, cancellationToken))
        {
            throw new NotFoundException(nameof(Branch), requestedBranchId);
        }

        // The contract sum and how the client is billed are money matters: only somebody with the
        // finance grant sets them; everybody else creates the site with the defaults.
        var money = await FinanceRules.HasFullAsync(_context, _currentUserService, cancellationToken);

        var project = new Project
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            CustomerId = customerId,
            BranchId = branchId,
            ParentProjectId = request.ParentProjectId,
            Address = request.Address?.Trim(),
            SiteContactPhone = request.SiteContactPhone?.Trim(),
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            CountryCode = countryCode,
            ShiftStartTime = request.ShiftStartTime,
            WorksSaturdays = request.WorksSaturdays,
            WorksSundays = request.WorksSundays,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Status = request.Status,
            ContractValue = money ? request.ContractValue : null,
            ClientHourlyRate = money ? request.ClientHourlyRate : null,
            BillingMode = money ? request.BillingMode : Domain.Enums.ProjectBillingMode.Hourly,
        };

        _context.Projects.Add(project);

        await _context.SaveChangesAsync(cancellationToken);

        // Best-effort: a new site in a country the calendar has nothing for
        // yet gets that country's public holidays without anyone visiting
        // the holiday page first — see the remarks on HolidayAutoSyncService.
        await _holidaySync.SyncIfMissingAsync(countryCode, cancellationToken);

        var created = await _context.Projects
            .AsNoTracking()
            .Where(p => p.Id == project.Id)
            .Select(ProjectMapping.Projection)
            .FirstAsync(cancellationToken);

        if (!money)
        {
            created.ContractValue = null;
            created.ClientHourlyRate = null;
        }

        return created;
    }
}
