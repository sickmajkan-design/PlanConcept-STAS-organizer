using Construction.Application.Common;
using Construction.Application.Features.Branches;
using Construction.Application.Features.Finance;
using Construction.Application.Common.Exceptions;
using Construction.Application.Common.Interfaces;
using Construction.Application.Common.Security;
using Construction.Application.Common.Spreadsheets;
using Construction.Application.Features.Costs;
using Construction.Application.Features.Costs.Queries.GetProjectCosts;
using Construction.Application.Features.Costs.Queries.GetToolCosts;
using Construction.Application.Features.Costs.Queries.GetVehicleCosts;
using Construction.Application.Features.TimeEntries;
using Construction.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Features.Exports.Queries;

/// <summary>A rendered file, ready to be returned as a download.</summary>
public sealed record ExportFile(string FileName, string ContentType, byte[] Content);

/// <summary>
/// Shared shape for the exports: a period, an optional narrowing, and the
/// language the headings should be in.
/// </summary>
/// <remarks>
/// The language is a parameter rather than an <c>Accept-Language</c> header
/// because the file outlives the request. Somebody emails the spreadsheet to
/// the accountant, and the accountant's browser never had an opinion about it.
/// Making it explicit also means the client can offer the choice, which it
/// should: the person exporting is not always the person reading.
/// </remarks>
/// <summary>An export that can be narrowed to a business unit, whose logo and name then head the file.</summary>
public interface IBranchExport
{
    Guid? BranchId { get; }
}

public abstract record ExportQueryBase
{
    public DateOnly From { get; init; }

    public DateOnly To { get; init; }

    /// <summary>`sr` or `en`. Serbian when unset.</summary>
    public string? Language { get; init; }
}

public class ExportQueryValidator<T> : AbstractValidator<T> where T : ExportQueryBase
{
    /// <summary>
    /// Widest period an export will cover.
    /// </summary>
    /// <remarks>
    /// Two years, matching the cost reports. An export is heavier than a
    /// report — it materialises every row rather than a total per site — so
    /// this is the bound that stops one request from reading the whole table.
    /// </remarks>
    public const int MaxDays = 732;

    public ExportQueryValidator()
    {
        RuleFor(x => x.From)
            .NotEqual(default(DateOnly)).WithMessage("A start date is required.");

        RuleFor(x => x.To)
            .NotEqual(default(DateOnly)).WithMessage("An end date is required.")
            .GreaterThanOrEqualTo(x => x.From)
            .WithMessage("The end of the period must not be before its start.")
            .Must((query, to) => to.DayNumber - query.From.DayNumber + 1 <= MaxDays)
            .WithMessage($"The period must not exceed {MaxDays} days.")
            .When(x => x.From != default);
    }
}

// ---- timesheets ------------------------------------------------------------

/// <summary>
/// The hours, row by row. The export payroll is actually run from.
/// </summary>
public sealed record ExportTimeEntriesQuery : ExportQueryBase, IBranchExport, IRequest<ExportFile>
{
    public Guid? EmployeeId { get; init; }

    public Guid? ProjectId { get; init; }

    /// <summary>Narrows the export to one business unit (poslovna jedinica).</summary>
    public Guid? BranchId { get; init; }

    /// <summary>
    /// With a business unit chosen: whose hours and pay count for it — those worked on its sites
    /// (<see cref="BranchBasis.Site"/>, the default) or those of the people it employs on the day
    /// (<see cref="BranchBasis.Employer"/>).
    /// </summary>
    public BranchBasis Basis { get; init; }

    /// <summary>
    /// Only hours somebody has signed off. On by default, because an export
    /// that mixes approved and unreviewed hours is not a payroll document.
    /// </summary>
    public bool ApprovedOnly { get; init; } = true;
}

public class ExportTimeEntriesQueryValidator
    : ExportQueryValidator<ExportTimeEntriesQuery>;

public class ExportTimeEntriesQueryHandler
    : IRequestHandler<ExportTimeEntriesQuery, ExportFile>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ISpreadsheetWriter _writer;

    public ExportTimeEntriesQueryHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService,
        IDateTimeProvider dateTimeProvider,
        ISpreadsheetWriter writer)
    {
        _context = context;
        _currentUserService = currentUserService;
        _dateTimeProvider = dateTimeProvider;
        _writer = writer;
    }

    public async Task<ExportFile> Handle(
        ExportTimeEntriesQuery request,
        CancellationToken cancellationToken)
    {
        // Refused rather than narrowed to the caller's own hours: a worker
        // wanting their own timesheet has it on the phone, and a spreadsheet
        // of one person's shifts is not what this endpoint is for.
        if (TimeEntryAccess.IsRestrictedToOwnEntries(_currentUserService.Role))
        {
            throw new ForbiddenAccessException("You may not export timesheets.");
        }

        var english = ExportLabels.IsEnglish(request.Language);

        var own = await ExportSiteScope.OwnAsync(_context, _currentUserService, _dateTimeProvider, cancellationToken);

        var query = _context.TimeEntries
            .AsNoTracking()
            .Narrow(own, _currentUserService.EmployeeId)
            .Where(t => t.EndedAt != null)
            .Where(t => DateOnly.FromDateTime(CompanyTime.InZone(t.StartedAt, CompanyTime.ZoneId)) >= request.From
                && DateOnly.FromDateTime(CompanyTime.InZone(t.StartedAt, CompanyTime.ZoneId)) <= request.To);

        if (request.ApprovedOnly)
        {
            query = query.Where(t => t.Status == TimeEntryStatus.Approved);
        }

        if (request.EmployeeId is { } employeeId)
        {
            query = query.Where(t => t.EmployeeId == employeeId);
        }

        if (request.ProjectId is { } projectId)
        {
            query = query.Where(t => t.ProjectId == projectId);
        }

        query = query.InBranch(request.BranchId, request.Basis);

        var rows = await query
            .OrderBy(t => t.StartedAt)
            .Select(t => new
            {
                Employee = t.Employee.FirstName + " " + t.Employee.LastName,
                IsContractor = t.Employee.Type == EmployeeType.Subcontractor,
                Project = t.Project != null ? t.Project.Name : null,
                t.StartedAt,
                EndedAt = t.EndedAt!.Value,
                t.BreakMinutes,
                t.WorkType,
                t.Status,
                t.Note,
                Branch = t.Project != null && t.Project.Branch != null ? t.Project.Branch.Name : null
            })
            .ToListAsync(cancellationToken);

        var sheet = new SpreadsheetSheet(
            ExportLabels.Get("sheet.timeEntries", english),
            [
                new(ExportLabels.Get("employee", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("project", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("date", english), SpreadsheetValueKind.Date),
                new(ExportLabels.Get("started", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("ended", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("break", english), SpreadsheetValueKind.Integer),
                new(ExportLabels.Get("worked", english), SpreadsheetValueKind.Duration),
                new(ExportLabels.Get("workType", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("status", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("note", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("branch", english), SpreadsheetValueKind.Text)
            ],
            rows.Select(r => (IReadOnlyList<object?>)
            [
                r.Employee,
                r.Project,
                CompanyTime.LocalDate(r.StartedAt),
                CompanyTime.ToLocal(r.StartedAt).ToString("HH:mm"),
                CompanyTime.ToLocal(r.EndedAt).ToString("HH:mm"),
                r.BreakMinutes,
                // Truncated the same way WorkedMinutes is, so a row here and
                // the same row on the timesheet screen cannot disagree by a
                // minute of rounding. A rejected shift is listed but left blank,
                // so that adding the column up gives the hours that count.
                r.Status == TimeEntryStatus.Rejected
                    ? (int?)null
                    : (int)(r.EndedAt - r.StartedAt).TotalMinutes - r.BreakMinutes,
                r.WorkType.ToString(),
                r.Status.ToString(),
                r.Note,
                r.Branch
            ]).ToList(),
            ContractorCells: ContractorMarks.Of(rows.Select(r => r.IsContractor)));

        return _writer.Render(sheet, "work-hours", request);
    }
}

/// <summary>Turns one sheet into a downloadable file with a useful name.</summary>
internal static class ExportFileFactory
{
    /// <summary>
    /// Names the file after what it holds and the period it covers, so a
    /// folder of exports is still readable a month later. ASCII only: a
    /// filename crossing an email gateway with Serbian diacritics comes out
    /// the other side mangled or quoted.
    /// </summary>
    public static ExportFile Render(
        this ISpreadsheetWriter writer,
        SpreadsheetSheet sheet,
        string prefix,
        ExportQueryBase request)
    {
        var fileName = $"{prefix}-{request.From:yyyy-MM-dd}-{request.To:yyyy-MM-dd}.xlsx";

        return new ExportFile(
            fileName,
            writer.ContentType,
            writer.Write(Spreadsheet.Of(sheet, GeneratedAtLabel(request.Language), (request as IBranchExport)?.BranchId)));
    }

    /// <summary>
    /// The multi-sheet form: a summary alongside the itemised detail behind
    /// it, in one workbook, so the reader never has to cross-reference a
    /// second download to see what a total is made of.
    /// </summary>
    public static ExportFile Render(
        this ISpreadsheetWriter writer,
        IReadOnlyList<SpreadsheetSheet> sheets,
        string prefix,
        ExportQueryBase request)
    {
        var fileName = $"{prefix}-{request.From:yyyy-MM-dd}-{request.To:yyyy-MM-dd}.xlsx";

        return new ExportFile(
            fileName,
            writer.ContentType,
            writer.Write(new Spreadsheet(sheets, GeneratedAtLabel(request.Language), (request as IBranchExport)?.BranchId)));
    }

    /// <summary>
    /// Names a directory export after the day it was taken, not a period —
    /// these are a snapshot of what is in the system now, not a report over a
    /// stretch of time.
    /// </summary>
    public static ExportFile RenderSnapshot(
        this ISpreadsheetWriter writer,
        SpreadsheetSheet sheet,
        string prefix,
        DateOnly takenOn,
        string? language,
        Guid? branchId = null)
    {
        var fileName = $"{prefix}-{takenOn:yyyy-MM-dd}.xlsx";

        return new ExportFile(
            fileName,
            writer.ContentType,
            writer.Write(Spreadsheet.Of(sheet, GeneratedAtLabel(language), branchId)));
    }

    /// <summary>
    /// "Generated 12.09.2026. 21:15" (or the English equivalent), stamped on
    /// every export — the mark of an actual report rather than a raw data
    /// dump, and the first thing anyone asks about a spreadsheet that
    /// disagrees with a later one: when was this taken.
    /// </summary>
    private static string GeneratedAtLabel(string? language)
    {
        var belgradeTime = TimeZoneInfo.ConvertTimeFromUtc(
            DateTime.UtcNow,
            TimeZoneInfo.FindSystemTimeZoneById("Europe/Belgrade"));

        return $"{ExportLabels.Get("generatedOn", ExportLabels.IsEnglish(language))} {belgradeTime:dd.MM.yyyy. HH:mm}";
    }
}

// ---- directories -----------------------------------------------------------

/// <summary>
/// Shared shape for a directory export: the same narrow filter the list
/// screen offers, and the language the headings should be in.
/// </summary>
/// <remarks>
/// No period: a directory is a roster of what exists right now, not a log of
/// events over a stretch of time, so there is nothing to bound it by. Every
/// matching row goes in the file — these lists run to the hundreds for a
/// construction firm, not the tens of thousands a date range would guard
/// against.
/// </remarks>
public abstract record DirectoryExportQueryBase
{
    public string? Search { get; init; }

    /// <summary>`sr` or `en`. Serbian when unset.</summary>
    public string? Language { get; init; }
}

public sealed record ExportEmployeesQuery : DirectoryExportQueryBase, IBranchExport, IRequest<ExportFile>
{
    public EmployeeStatus? Status { get; init; }

    /// <summary>Narrows the export to the employees of one business unit — the unit that employs them now.</summary>
    public Guid? BranchId { get; init; }
}

public class ExportEmployeesQueryHandler : IRequestHandler<ExportEmployeesQuery, ExportFile>
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpreadsheetWriter _writer;

    public ExportEmployeesQueryHandler(
        IApplicationDbContext context,
        IDateTimeProvider dateTimeProvider,
        ICurrentUserService currentUserService,
        ISpreadsheetWriter writer)
    {
        _context = context;
        _dateTimeProvider = dateTimeProvider;
        _currentUserService = currentUserService;
        _writer = writer;
    }

    public async Task<ExportFile> Handle(ExportEmployeesQuery request, CancellationToken cancellationToken)
    {
        var english = ExportLabels.IsEnglish(request.Language);

        var own = await ExportSiteScope.OwnAsync(_context, _currentUserService, _dateTimeProvider, cancellationToken);
        var self = _currentUserService.EmployeeId;
        var today = _dateTimeProvider.Today;

        var query = _context.Employees.AsNoTracking().Narrow(own, self, today);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var pattern = SearchPattern.Contains(request.Search);

            query = query.Where(e =>
                EF.Functions.Like((e.FirstName + " " + e.LastName).ToLower(), pattern, SearchPattern.Escape) ||
                EF.Functions.Like(e.EmployeeNumber.ToLower(), pattern, SearchPattern.Escape) ||
                EF.Functions.Like(e.Position.ToLower(), pattern, SearchPattern.Escape));
        }

        if (request.Status is { } status)
        {
            query = query.Where(e => e.Status == status);
        }

        if (request.BranchId is { } branchId)
        {
            query = query.Where(e => e.BranchPeriods.Any(p => p.Branch.Path.Contains(BranchTree.Token(branchId)) && p.EndDate == null));
        }

        var rows = await query
            .OrderBy(e => e.LastName).ThenBy(e => e.FirstName)
            .Select(e => new
            {
                e.EmployeeNumber,
                Name = e.FirstName + " " + e.LastName,
                e.Position,
                e.Status,
                e.Phone,
                e.Email,
                e.EmploymentDate,
                IsContractor = e.Type == EmployeeType.Subcontractor,
                e.ContractorCompany,
                e.EngagementEndDate,
                Branch = e.BranchPeriods.Where(p => p.EndDate == null).Select(p => p.Branch.Name).FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        var sheet = new SpreadsheetSheet(
            ExportLabels.Get("sheet.employees", english),
            [
                new(ExportLabels.Get("employeeNumber", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("employee", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("position", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("status", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("phone", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("email", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("employedOn", english), SpreadsheetValueKind.Date),
                new(ExportLabels.Get("branch", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("employeeType", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("contractorCompany", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("engagementEnd", english), SpreadsheetValueKind.Date)
            ],
            rows.Select(r => (IReadOnlyList<object?>)
            [
                r.EmployeeNumber,
                r.Name,
                r.Position,
                r.Status.ToString(),
                r.Phone,
                r.Email,
                r.EmploymentDate,
                r.Branch,
                ExportLabels.Get(r.IsContractor ? "typeSubcontractor" : "typeEmployee", english),
                r.ContractorCompany,
                r.EngagementEndDate
            ]).ToList(),
            ContractorCells: ContractorMarks.Of(rows.Select(r => r.IsContractor), column: 1));

        return _writer.RenderSnapshot(
            sheet, "employees", _dateTimeProvider.Today, request.Language, request.BranchId);
    }
}

public sealed record ExportProjectsQuery : DirectoryExportQueryBase, IBranchExport, IRequest<ExportFile>
{
    public ProjectStatus? Status { get; init; }

    /// <summary>Narrows the export to one business unit (poslovna jedinica).</summary>
    public Guid? BranchId { get; init; }
}

public class ExportProjectsQueryHandler : IRequestHandler<ExportProjectsQuery, ExportFile>
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpreadsheetWriter _writer;

    public ExportProjectsQueryHandler(
        IApplicationDbContext context,
        IDateTimeProvider dateTimeProvider,
        ICurrentUserService currentUserService,
        ISpreadsheetWriter writer)
    {
        _context = context;
        _dateTimeProvider = dateTimeProvider;
        _currentUserService = currentUserService;
        _writer = writer;
    }

    public async Task<ExportFile> Handle(ExportProjectsQuery request, CancellationToken cancellationToken)
    {
        var english = ExportLabels.IsEnglish(request.Language);

        var own = await ExportSiteScope.OwnAsync(_context, _currentUserService, _dateTimeProvider, cancellationToken);
        var self = _currentUserService.EmployeeId;
        var today = _dateTimeProvider.Today;

        var query = _context.Projects.AsNoTracking().Narrow(own);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var pattern = SearchPattern.Contains(request.Search);

            query = query.Where(p =>
                EF.Functions.Like(p.Name.ToLower(), pattern, SearchPattern.Escape) ||
                (p.Customer != null && EF.Functions.Like(p.Customer.Name.ToLower(), pattern, SearchPattern.Escape)) ||
                (p.Address != null && EF.Functions.Like(p.Address.ToLower(), pattern, SearchPattern.Escape)));
        }

        if (request.Status is { } status)
        {
            query = query.Where(p => p.Status == status);
        }

        query = query.InBranch(request.BranchId);

        var rows = await query
            .OrderBy(p => p.Name)
            .Select(p => new
            {
                p.Name,
                CustomerName = p.Customer != null ? p.Customer.Name : null,
                p.Status,
                p.Address,
                p.StartDate,
                p.EndDate,
                EmployeeCount = p.EmployeeAssignments.Count(a => a.EndDate == null),
                Branch = p.Branch != null ? p.Branch.Name : null
            })
            .ToListAsync(cancellationToken);

        var sheet = new SpreadsheetSheet(
            ExportLabels.Get("sheet.projects", english),
            [
                new(ExportLabels.Get("project", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("client", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("status", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("address", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("startDate", english), SpreadsheetValueKind.Date),
                new(ExportLabels.Get("endDate", english), SpreadsheetValueKind.Date),
                new(ExportLabels.Get("crew", english), SpreadsheetValueKind.Integer),
                new(ExportLabels.Get("branch", english), SpreadsheetValueKind.Text)
            ],
            rows.Select(r => (IReadOnlyList<object?>)
            [
                r.Name,
                r.CustomerName,
                r.Status.ToString(),
                r.Address,
                r.StartDate,
                r.EndDate,
                r.EmployeeCount,
                r.Branch
            ]).ToList());

        return _writer.RenderSnapshot(
            sheet, "projects", _dateTimeProvider.Today, request.Language, request.BranchId);
    }
}

public sealed record ExportVehiclesQuery : DirectoryExportQueryBase, IBranchExport, IRequest<ExportFile>
{
    public VehicleStatus? Status { get; init; }

    /// <summary>Narrows the export to one business unit (poslovna jedinica).</summary>
    public Guid? BranchId { get; init; }
}

public class ExportVehiclesQueryHandler : IRequestHandler<ExportVehiclesQuery, ExportFile>
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpreadsheetWriter _writer;

    public ExportVehiclesQueryHandler(
        IApplicationDbContext context,
        IDateTimeProvider dateTimeProvider,
        ICurrentUserService currentUserService,
        ISpreadsheetWriter writer)
    {
        _context = context;
        _dateTimeProvider = dateTimeProvider;
        _currentUserService = currentUserService;
        _writer = writer;
    }

    public async Task<ExportFile> Handle(ExportVehiclesQuery request, CancellationToken cancellationToken)
    {
        var english = ExportLabels.IsEnglish(request.Language);

        var own = await ExportSiteScope.OwnAsync(_context, _currentUserService, _dateTimeProvider, cancellationToken);
        var self = _currentUserService.EmployeeId;
        var today = _dateTimeProvider.Today;

        var query = _context.Vehicles.AsNoTracking().Narrow(own, self);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var pattern = SearchPattern.Contains(request.Search);

            query = query.Where(v =>
                EF.Functions.Like(v.Brand.ToLower(), pattern, SearchPattern.Escape) ||
                EF.Functions.Like(v.Model.ToLower(), pattern, SearchPattern.Escape) ||
                EF.Functions.Like(v.RegistrationNumber.ToLower(), pattern, SearchPattern.Escape) ||
                (v.TdNumber != null && EF.Functions.Like(v.TdNumber.ToLower(), pattern, SearchPattern.Escape)));
        }

        if (request.Status is { } status)
        {
            query = query.Where(v => v.Status == status);
        }

        query = query.InBranch(request.BranchId);

        var rows = await query
            .OrderBy(v => v.Brand).ThenBy(v => v.Model)
            .Select(v => new
            {
                v.Brand,
                v.Model,
                v.RegistrationNumber,
                v.TdNumber,
                v.RegistrationValidUntil,
                v.TechnicalInspectionValidUntil,
                v.InsuranceValidUntil,
                v.NextServiceDue,
                v.RentedUntil,
                v.FuelType,
                v.Status,
                AssignedTo = v.AssignedEmployee != null
                    ? v.AssignedEmployee.FirstName + " " + v.AssignedEmployee.LastName
                    : null,
                Branch = v.Branch != null
                    ? v.Branch.Name
                    : v.AssignedProject != null && v.AssignedProject.Branch != null ? v.AssignedProject.Branch.Name : null
            })
            .ToListAsync(cancellationToken);

        var sheet = new SpreadsheetSheet(
            ExportLabels.Get("sheet.vehicles", english),
            [
                new(ExportLabels.Get("vehicle", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("registration", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("tdNumber", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("registrationValidUntil", english), SpreadsheetValueKind.Date),
                new(ExportLabels.Get("inspectionValidUntil", english), SpreadsheetValueKind.Date),
                new(ExportLabels.Get("insuranceValidUntil", english), SpreadsheetValueKind.Date),
                new(ExportLabels.Get("nextServiceDue", english), SpreadsheetValueKind.Date),
                new(ExportLabels.Get("rentedUntil", english), SpreadsheetValueKind.Date),
                new(ExportLabels.Get("fuelType", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("status", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("assignedTo", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("branch", english), SpreadsheetValueKind.Text)
            ],
            rows.Select(r => (IReadOnlyList<object?>)
            [
                $"{r.Brand} {r.Model}",
                r.RegistrationNumber,
                r.TdNumber,
                r.RegistrationValidUntil,
                r.TechnicalInspectionValidUntil,
                r.InsuranceValidUntil,
                r.NextServiceDue,
                r.RentedUntil,
                r.FuelType.ToString(),
                r.Status.ToString(),
                r.AssignedTo,
                r.Branch
            ]).ToList());

        return _writer.RenderSnapshot(
            sheet, "vehicles", _dateTimeProvider.Today, request.Language, request.BranchId);
    }
}

public sealed record ExportToolsQuery : DirectoryExportQueryBase, IBranchExport, IRequest<ExportFile>
{
    public ToolStatus? Status { get; init; }

    /// <summary>Narrows the export to one business unit (poslovna jedinica).</summary>
    public Guid? BranchId { get; init; }
}

public class ExportToolsQueryHandler : IRequestHandler<ExportToolsQuery, ExportFile>
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpreadsheetWriter _writer;

    public ExportToolsQueryHandler(
        IApplicationDbContext context,
        IDateTimeProvider dateTimeProvider,
        ICurrentUserService currentUserService,
        ISpreadsheetWriter writer)
    {
        _context = context;
        _dateTimeProvider = dateTimeProvider;
        _currentUserService = currentUserService;
        _writer = writer;
    }

    public async Task<ExportFile> Handle(ExportToolsQuery request, CancellationToken cancellationToken)
    {
        var english = ExportLabels.IsEnglish(request.Language);

        var own = await ExportSiteScope.OwnAsync(_context, _currentUserService, _dateTimeProvider, cancellationToken);
        var self = _currentUserService.EmployeeId;
        var today = _dateTimeProvider.Today;

        var query = _context.Tools.AsNoTracking().Narrow(own, self);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var pattern = SearchPattern.Contains(request.Search);

            query = query.Where(tool =>
                EF.Functions.Like(tool.Name.ToLower(), pattern, SearchPattern.Escape) ||
                (tool.Category != null && EF.Functions.Like(tool.Category.ToLower(), pattern, SearchPattern.Escape)) ||
                (tool.SerialNumber != null && EF.Functions.Like(tool.SerialNumber.ToLower(), pattern, SearchPattern.Escape)));
        }

        if (request.Status is { } status)
        {
            query = query.Where(tool => tool.Status == status);
        }

        query = query.InBranch(request.BranchId);

        var rows = await query
            .OrderBy(tool => tool.Name)
            .Select(tool => new
            {
                tool.Name,
                tool.Category,
                tool.SerialNumber,
                tool.Status,
                AssignedTo = tool.AssignedEmployee != null
                    ? tool.AssignedEmployee.FirstName + " " + tool.AssignedEmployee.LastName
                    : tool.AssignedProject != null ? tool.AssignedProject.Name : null,
                Branch = tool.Branch != null
                    ? tool.Branch.Name
                    : tool.AssignedProject != null && tool.AssignedProject.Branch != null ? tool.AssignedProject.Branch.Name : null
            })
            .ToListAsync(cancellationToken);

        var sheet = new SpreadsheetSheet(
            ExportLabels.Get("sheet.tools", english),
            [
                new(ExportLabels.Get("tool", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("category", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("serialNumber", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("status", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("heldBy", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("branch", english), SpreadsheetValueKind.Text)
            ],
            rows.Select(r => (IReadOnlyList<object?>)
            [
                r.Name,
                r.Category,
                r.SerialNumber,
                r.Status.ToString(),
                r.AssignedTo,
                r.Branch
            ]).ToList());

        return _writer.RenderSnapshot(
            sheet, "tools", _dateTimeProvider.Today, request.Language, request.BranchId);
    }
}

// ---- cost reports ----------------------------------------------------------

/// <summary>
/// The project cost report as a spreadsheet.
/// </summary>
/// <remarks>
/// Built on top of <see cref="GetProjectCostsQuery"/> rather than repeating
/// its arithmetic. The report and the export must never disagree, and the only
/// way to guarantee that is for one to be the other.
/// </remarks>
public sealed record ExportProjectCostsQuery : ExportQueryBase, IBranchExport, IRequest<ExportFile>
{
    public Guid? ProjectId { get; init; }

    /// <summary>Narrows the export to one business unit (poslovna jedinica).</summary>
    public Guid? BranchId { get; init; }
}

public class ExportProjectCostsQueryValidator
    : ExportQueryValidator<ExportProjectCostsQuery>;

public class ExportProjectCostsQueryHandler
    : IRequestHandler<ExportProjectCostsQuery, ExportFile>
{
    private readonly IMediator _mediator;
    private readonly IApplicationDbContext _context;
    private readonly ISpreadsheetWriter _writer;

    public ExportProjectCostsQueryHandler(
        IMediator mediator,
        IApplicationDbContext context,
        ISpreadsheetWriter writer)
    {
        _mediator = mediator;
        _context = context;
        _writer = writer;
    }

    public async Task<ExportFile> Handle(
        ExportProjectCostsQuery request,
        CancellationToken cancellationToken)
    {
        // Authorisation, the labour split and the totals all come from the
        // report, so a foreman's export withholds exactly what their screen
        // does.
        var report = await _mediator.Send(
            new GetProjectCostsQuery
            {
                From = request.From,
                To = request.To,
                ProjectId = request.ProjectId,
                BranchId = request.BranchId
            },
            cancellationToken);

        var english = ExportLabels.IsEnglish(request.Language);

        // The unit of each site, so a workbook for all units shows which one a row belongs to.
        var reportProjectIds = report.Rows.Select(r => r.ProjectId).ToList();
        var branchNames = await _context.Projects
            .AsNoTracking()
            .Where(p => reportProjectIds.Contains(p.Id) && p.Branch != null)
            .Select(p => new { p.Id, Name = p.Branch!.Name })
            .ToDictionaryAsync(p => p.Id, p => p.Name, cancellationToken);

        List<SpreadsheetColumn> columns =
        [
            new(ExportLabels.Get("project", english), SpreadsheetValueKind.Text)
        ];

        if (report.IncludesLabour)
        {
            columns.Add(new(ExportLabels.Get("hours", english), SpreadsheetValueKind.Duration));
            columns.Add(new(ExportLabels.Get("labourCost", english), SpreadsheetValueKind.Money));
            columns.Add(new(ExportLabels.Get("unpricedHours", english), SpreadsheetValueKind.Duration));
        }

        columns.Add(new(ExportLabels.Get("materialCost", english), SpreadsheetValueKind.Money));
        columns.Add(new(ExportLabels.Get("generalExpenseCost", english), SpreadsheetValueKind.Money));
        columns.Add(new(ExportLabels.Get("accommodationCost", english), SpreadsheetValueKind.Money));
        columns.Add(new(ExportLabels.Get("total", english), SpreadsheetValueKind.Money));
        columns.Add(new(ExportLabels.Get("materialsOnSite", english), SpreadsheetValueKind.Money));

        if (report.IncludesLabour)
        {
            columns.Add(new(ExportLabels.Get("manualPay", english), SpreadsheetValueKind.Money));
        }

        columns.Add(new(ExportLabels.Get("branch", english), SpreadsheetValueKind.Text));

        var rows = new List<IReadOnlyList<object?>>();

        foreach (var row in report.Rows)
        {
            List<object?> cells = [row.ProjectName];

            if (report.IncludesLabour)
            {
                cells.Add(row.LabourMinutes);
                cells.Add(row.LabourCost);
                // Left empty rather than zero when everything was priced, so
                // the column draws the eye only when it has something to say.
                cells.Add(row.UnpricedMinutes == 0 ? null : row.UnpricedMinutes);
            }

            cells.Add(row.MaterialCost);
            cells.Add(row.GeneralExpenseCost);
            cells.Add(row.AccommodationCost);
            cells.Add(row.Total);
            cells.Add(row.MaterialsOnSiteValue);

            if (report.IncludesLabour)
            {
                cells.Add(row.ManualPayAmount);
            }

            cells.Add(branchNames.GetValueOrDefault(row.ProjectId));

            rows.Add(cells);
        }

        // The total sits in the sheet rather than being left to the reader:
        // an exported report that does not add up to the screen it came from
        // is the first thing anyone would query.
        if (rows.Count > 0)
        {
            List<object?> totals = [ExportLabels.Get("grandTotal", english)];

            if (report.IncludesLabour)
            {
                totals.Add(report.Rows.Sum(r => r.LabourMinutes));
                totals.Add(report.TotalLabourCost);
                totals.Add(null);
            }

            totals.Add(report.TotalMaterialCost);
            totals.Add(report.TotalGeneralExpenseCost);
            totals.Add(report.TotalAccommodationCost);
            totals.Add(report.Total);
            totals.Add(report.TotalMaterialsOnSiteValue);

            if (report.IncludesLabour)
            {
                totals.Add(report.TotalManualPayAmount);
            }

            totals.Add(null);

            rows.Add(totals);
        }

        var summarySheet = new SpreadsheetSheet(
            ExportLabels.Get("sheet.projectCosts", english), columns, rows);

        // A total is only as trustworthy as the reader's ability to check it.
        // The same two ledgers behind "Manual pay" and "Other costs" on the
        // summary sheet — Finance Entries and General Expenses — are listed
        // here row by row, one per employee/entry, so nobody has to take the
        // sums on faith or open a second export to see what is in them.
        var generalExpensesSheet = await BuildGeneralExpensesSheet(request, english, cancellationToken);

        List<SpreadsheetSheet> sheets = [summarySheet];

        if (report.IncludesLabour)
        {
            sheets.Add(await BuildManualPaySheet(request, english, cancellationToken));
        }

        sheets.Add(generalExpensesSheet);

        return _writer.Render(sheets, "project-costs", request);
    }

    private async Task<SpreadsheetSheet> BuildManualPaySheet(
        ExportProjectCostsQuery request,
        bool english,
        CancellationToken cancellationToken)
    {
        var query = _context.FinanceEntries
            .AsNoTracking()
            .InBranch(request.BranchId)
            .Where(e => e.OccurredOn >= request.From && e.OccurredOn <= request.To);

        if (request.ProjectId is { } projectId)
        {
            query = query.Where(e => e.ProjectId == projectId);
        }

        var rows = await query
            .OrderBy(e => e.OccurredOn)
            .ThenBy(e => e.CreatedAt)
            .Select(e => new
            {
                Project = e.Project != null ? e.Project.Name : null,
                Employee = e.Employee.FirstName + " " + e.Employee.LastName,
                e.Kind,
                e.OccurredOn,
                e.HoursWorked,
                e.Amount,
                RecordedBy = e.RecordedByUser != null ? e.RecordedByUser.Email : null,
                e.Note
            })
            .ToListAsync(cancellationToken);

        return new SpreadsheetSheet(
            ExportLabels.Get("sheet.financeEntries", english),
            [
                new(ExportLabels.Get("project", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("employee", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("kind", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("date", english), SpreadsheetValueKind.Date),
                new(ExportLabels.Get("hours", english), SpreadsheetValueKind.Quantity),
                new(ExportLabels.Get("amount", english), SpreadsheetValueKind.Money),
                new(ExportLabels.Get("recordedBy", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("note", english), SpreadsheetValueKind.Text)
            ],
            rows.Select(r => (IReadOnlyList<object?>)
            [
                r.Project,
                r.Employee,
                r.Kind.ToString(),
                r.OccurredOn,
                r.HoursWorked,
                r.Amount,
                r.RecordedBy,
                r.Note
            ]).ToList());
    }

    private async Task<SpreadsheetSheet> BuildGeneralExpensesSheet(
        ExportProjectCostsQuery request,
        bool english,
        CancellationToken cancellationToken)
    {
        var query = _context.GeneralExpenses
            .AsNoTracking()
            .InBranch(request.BranchId)
            .Where(e => e.OccurredOn >= request.From && e.OccurredOn <= request.To);

        if (request.ProjectId is { } projectId)
        {
            query = query.Where(e => e.ProjectId == projectId);
        }

        var rows = await query
            .OrderBy(e => e.OccurredOn)
            .ThenBy(e => e.CreatedAt)
            .Select(e => new
            {
                Project = e.Project != null ? e.Project.Name : null,
                e.Category,
                e.OccurredOn,
                e.Amount,
                Employee = e.Employee != null ? e.Employee.FirstName + " " + e.Employee.LastName : null,
                e.Supplier,
                e.Note
            })
            .ToListAsync(cancellationToken);

        return new SpreadsheetSheet(
            ExportLabels.Get("sheet.generalExpenses", english),
            [
                new(ExportLabels.Get("project", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("category", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("date", english), SpreadsheetValueKind.Date),
                new(ExportLabels.Get("amount", english), SpreadsheetValueKind.Money),
                new(ExportLabels.Get("employee", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("supplier", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("note", english), SpreadsheetValueKind.Text)
            ],
            rows.Select(r => (IReadOnlyList<object?>)
            [
                r.Project,
                r.Category.ToString(),
                r.OccurredOn,
                r.Amount,
                r.Employee,
                r.Supplier,
                r.Note
            ]).ToList());
    }
}

public sealed record ExportVehicleCostsQuery : ExportQueryBase, IBranchExport, IRequest<ExportFile>
{
    public Guid? VehicleId { get; init; }

    /// <summary>Narrows the export to one business unit (poslovna jedinica).</summary>
    public Guid? BranchId { get; init; }
}

public class ExportVehicleCostsQueryValidator
    : ExportQueryValidator<ExportVehicleCostsQuery>;

public class ExportVehicleCostsQueryHandler
    : IRequestHandler<ExportVehicleCostsQuery, ExportFile>
{
    private readonly IMediator _mediator;
    private readonly IApplicationDbContext _context;
    private readonly ISpreadsheetWriter _writer;

    public ExportVehicleCostsQueryHandler(
        IMediator mediator,
        IApplicationDbContext context,
        ISpreadsheetWriter writer)
    {
        _mediator = mediator;
        _context = context;
        _writer = writer;
    }

    public async Task<ExportFile> Handle(
        ExportVehicleCostsQuery request,
        CancellationToken cancellationToken)
    {
        var report = await _mediator.Send(
            new GetVehicleCostsQuery
            {
                From = request.From,
                To = request.To,
                VehicleId = request.VehicleId,
                BranchId = request.BranchId
            },
            cancellationToken);

        var english = ExportLabels.IsEnglish(request.Language);

        var summarySheet = new SpreadsheetSheet(
            ExportLabels.Get("sheet.vehicleCosts", english),
            [
                new(ExportLabels.Get("vehicle", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("fuelCost", english), SpreadsheetValueKind.Money),
                new(ExportLabels.Get("litres", english), SpreadsheetValueKind.Quantity),
                new(ExportLabels.Get("distance", english), SpreadsheetValueKind.Integer),
                new(ExportLabels.Get("consumption", english), SpreadsheetValueKind.Quantity),
                new(ExportLabels.Get("serviceCost", english), SpreadsheetValueKind.Money),
                new(ExportLabels.Get("otherCost", english), SpreadsheetValueKind.Money),
                new(ExportLabels.Get("rentalCost", english), SpreadsheetValueKind.Money),
                new(ExportLabels.Get("total", english), SpreadsheetValueKind.Money),
                new(ExportLabels.Get("revenue", english), SpreadsheetValueKind.Money),
                new(ExportLabels.Get("profit", english), SpreadsheetValueKind.Money)
            ],
            report.Rows
                .Select(r => (IReadOnlyList<object?>)
                [
                    r.VehicleName,
                    r.FuelCost,
                    r.Litres,
                    r.DistanceKm,
                    r.LitresPer100Km,
                    r.ServiceCost,
                    r.OtherCost,
                    r.RentalCost,
                    r.Total,
                    r.Revenue,
                    r.Profit
                ])
                .Concat(report.Rows.Count == 0
                    ? []
                    : new[]
                    {
                        (IReadOnlyList<object?>)
                        [
                            ExportLabels.Get("grandTotal", english),
                            report.TotalFuelCost,
                            report.TotalLitres,
                            null,
                            // Deliberately blank: an average of averages is
                            // not the fleet's consumption, and putting a
                            // plausible wrong number here is worse than a gap.
                            null,
                            null,
                            null,
                            report.TotalRentalCost,
                            report.Total,
                            report.TotalRevenue,
                            report.TotalProfit
                        ]
                    })
                .ToList());

        // The two ledgers the summary's Fuel/Service/Other and Rental columns
        // are built from, listed row by row — so nobody has to take a fleet
        // cost total on faith. Revenue from renting a vehicle out to another
        // company is a separate concern — it is not a cost, so it belongs to
        // its own report, not itemised here alongside what the fleet cost.
        List<SpreadsheetSheet> sheets =
        [
            summarySheet,
            await BuildVehicleExpensesSheet(request, english, cancellationToken),
            await BuildVehicleRentalRatesSheet(request, english, cancellationToken)
        ];

        return _writer.Render(sheets, "vehicle-costs", request);
    }

    private async Task<SpreadsheetSheet> BuildVehicleExpensesSheet(
        ExportVehicleCostsQuery request, bool english, CancellationToken cancellationToken)
    {
        var branchVehicles = await BranchScope.VehicleIdsAsync(_context, request.BranchId, cancellationToken);

        var query = _context.VehicleExpenses
            .AsNoTracking()
            .Where(e => e.Status != VehicleExpenseStatus.Rejected)
            .Where(e => branchVehicles == null || branchVehicles.Contains(e.VehicleId))
            .Where(e => e.OccurredOn >= request.From && e.OccurredOn <= request.To);

        if (request.VehicleId is { } vehicleId)
        {
            query = query.Where(e => e.VehicleId == vehicleId);
        }

        var rows = await query
            .OrderBy(e => e.OccurredOn)
            .ThenBy(e => e.CreatedAt)
            .Select(e => new
            {
                Vehicle = e.Vehicle.Brand + " " + e.Vehicle.Model + " (" + e.Vehicle.RegistrationNumber + ")",
                e.Kind,
                e.OccurredOn,
                e.Amount,
                e.Litres,
                e.OdometerKm,
                e.Supplier,
                RecordedBy = e.RecordedByUser != null ? e.RecordedByUser.Email : null,
                e.Note
            })
            .ToListAsync(cancellationToken);

        return new SpreadsheetSheet(
            ExportLabels.Get("sheet.vehicleExpenses", english),
            [
                new(ExportLabels.Get("vehicle", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("kind", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("date", english), SpreadsheetValueKind.Date),
                new(ExportLabels.Get("amount", english), SpreadsheetValueKind.Money),
                new(ExportLabels.Get("litres", english), SpreadsheetValueKind.Quantity),
                new(ExportLabels.Get("odometer", english), SpreadsheetValueKind.Integer),
                new(ExportLabels.Get("supplier", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("recordedBy", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("note", english), SpreadsheetValueKind.Text)
            ],
            rows.Select(r => (IReadOnlyList<object?>)
            [
                r.Vehicle, r.Kind.ToString(), r.OccurredOn, r.Amount,
                r.Litres, r.OdometerKm, r.Supplier, r.RecordedBy, r.Note
            ]).ToList());
    }

    private async Task<SpreadsheetSheet> BuildVehicleRentalRatesSheet(
        ExportVehicleCostsQuery request, bool english, CancellationToken cancellationToken)
    {
        var branchVehicles = await BranchScope.VehicleIdsAsync(_context, request.BranchId, cancellationToken);

        var query = _context.VehicleRentalRates
            .AsNoTracking()
            .Where(r => branchVehicles == null || branchVehicles.Contains(r.VehicleId))
            .Where(r => r.StartDate <= request.To && (r.EndDate == null || r.EndDate >= request.From));

        if (request.VehicleId is { } vehicleId)
        {
            query = query.Where(r => r.VehicleId == vehicleId);
        }

        var rows = await query
            .OrderBy(r => r.StartDate)
            .Select(r => new
            {
                Vehicle = r.Vehicle.Brand + " " + r.Vehicle.Model + " (" + r.Vehicle.RegistrationNumber + ")",
                r.MonthlyAmount,
                r.Provider,
                r.StartDate,
                r.EndDate,
                r.Note
            })
            .ToListAsync(cancellationToken);

        return new SpreadsheetSheet(
            ExportLabels.Get("sheet.rentalRates", english),
            [
                new(ExportLabels.Get("vehicle", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("monthlyAmount", english), SpreadsheetValueKind.Money),
                new(ExportLabels.Get("provider", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("startDate", english), SpreadsheetValueKind.Date),
                new(ExportLabels.Get("endDate", english), SpreadsheetValueKind.Date),
                new(ExportLabels.Get("note", english), SpreadsheetValueKind.Text)
            ],
            rows.Select(r => (IReadOnlyList<object?>)
            [
                r.Vehicle, r.MonthlyAmount, r.Provider, r.StartDate, r.EndDate, r.Note
            ]).ToList());
    }

}

// ---- tool costs -------------------------------------------------------------

/// <summary>The tool cost report as a spreadsheet. Mirrors <see cref="ExportVehicleCostsQuery"/> exactly, tool for vehicle.</summary>
public sealed record ExportToolCostsQuery : ExportQueryBase, IBranchExport, IRequest<ExportFile>
{
    public Guid? ToolId { get; init; }

    /// <summary>Narrows the export to one business unit (poslovna jedinica).</summary>
    public Guid? BranchId { get; init; }
}

public class ExportToolCostsQueryValidator
    : ExportQueryValidator<ExportToolCostsQuery>;

public class ExportToolCostsQueryHandler
    : IRequestHandler<ExportToolCostsQuery, ExportFile>
{
    private readonly IMediator _mediator;
    private readonly IApplicationDbContext _context;
    private readonly ISpreadsheetWriter _writer;

    public ExportToolCostsQueryHandler(
        IMediator mediator,
        IApplicationDbContext context,
        ISpreadsheetWriter writer)
    {
        _mediator = mediator;
        _context = context;
        _writer = writer;
    }

    public async Task<ExportFile> Handle(
        ExportToolCostsQuery request,
        CancellationToken cancellationToken)
    {
        var report = await _mediator.Send(
            new GetToolCostsQuery
            {
                From = request.From,
                To = request.To,
                ToolId = request.ToolId,
                BranchId = request.BranchId
            },
            cancellationToken);

        var english = ExportLabels.IsEnglish(request.Language);

        var summarySheet = new SpreadsheetSheet(
            ExportLabels.Get("sheet.toolCosts", english),
            [
                new(ExportLabels.Get("tool", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("repairCost", english), SpreadsheetValueKind.Money),
                new(ExportLabels.Get("maintenanceCost", english), SpreadsheetValueKind.Money),
                new(ExportLabels.Get("otherCost", english), SpreadsheetValueKind.Money),
                new(ExportLabels.Get("rentalCost", english), SpreadsheetValueKind.Money),
                new(ExportLabels.Get("total", english), SpreadsheetValueKind.Money),
                new(ExportLabels.Get("revenue", english), SpreadsheetValueKind.Money),
                new(ExportLabels.Get("profit", english), SpreadsheetValueKind.Money)
            ],
            report.Rows
                .Select(r => (IReadOnlyList<object?>)
                [
                    r.ToolName,
                    r.RepairCost,
                    r.MaintenanceCost,
                    r.OtherCost,
                    r.RentalCost,
                    r.Total,
                    r.Revenue,
                    r.Profit
                ])
                .Concat(report.Rows.Count == 0
                    ? []
                    : new[]
                    {
                        (IReadOnlyList<object?>)
                        [
                            ExportLabels.Get("grandTotal", english),
                            report.Rows.Sum(r => r.RepairCost),
                            report.Rows.Sum(r => r.MaintenanceCost),
                            report.Rows.Sum(r => r.OtherCost),
                            report.TotalRentalCost,
                            report.Total,
                            report.TotalRevenue,
                            report.TotalProfit
                        ]
                    })
                .ToList());

        List<SpreadsheetSheet> sheets =
        [
            summarySheet,
            await BuildToolExpensesSheet(request, english, cancellationToken),
            await BuildToolRentalRatesSheet(request, english, cancellationToken)
        ];

        return _writer.Render(sheets, "tool-costs", request);
    }

    private async Task<SpreadsheetSheet> BuildToolExpensesSheet(
        ExportToolCostsQuery request, bool english, CancellationToken cancellationToken)
    {
        var branchTools = await BranchScope.ToolIdsAsync(_context, request.BranchId, cancellationToken);

        var query = _context.ToolExpenses
            .AsNoTracking()
            .Where(e => branchTools == null || branchTools.Contains(e.ToolId))
            .Where(e => e.OccurredOn >= request.From && e.OccurredOn <= request.To);

        if (request.ToolId is { } toolId)
        {
            query = query.Where(e => e.ToolId == toolId);
        }

        var rows = await query
            .OrderBy(e => e.OccurredOn)
            .ThenBy(e => e.CreatedAt)
            .Select(e => new
            {
                Tool = e.Tool.Name,
                e.Kind,
                e.OccurredOn,
                e.Amount,
                e.Supplier,
                RecordedBy = e.RecordedByUser != null ? e.RecordedByUser.Email : null,
                e.Note
            })
            .ToListAsync(cancellationToken);

        return new SpreadsheetSheet(
            ExportLabels.Get("sheet.toolExpenses", english),
            [
                new(ExportLabels.Get("tool", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("kind", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("date", english), SpreadsheetValueKind.Date),
                new(ExportLabels.Get("amount", english), SpreadsheetValueKind.Money),
                new(ExportLabels.Get("supplier", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("recordedBy", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("note", english), SpreadsheetValueKind.Text)
            ],
            rows.Select(r => (IReadOnlyList<object?>)
            [
                r.Tool, r.Kind.ToString(), r.OccurredOn, r.Amount, r.Supplier, r.RecordedBy, r.Note
            ]).ToList());
    }

    private async Task<SpreadsheetSheet> BuildToolRentalRatesSheet(
        ExportToolCostsQuery request, bool english, CancellationToken cancellationToken)
    {
        var branchTools = await BranchScope.ToolIdsAsync(_context, request.BranchId, cancellationToken);

        var query = _context.ToolRentalRates
            .AsNoTracking()
            .Where(r => branchTools == null || branchTools.Contains(r.ToolId))
            .Where(r => r.StartDate <= request.To && (r.EndDate == null || r.EndDate >= request.From));

        if (request.ToolId is { } toolId)
        {
            query = query.Where(r => r.ToolId == toolId);
        }

        var rows = await query
            .OrderBy(r => r.StartDate)
            .Select(r => new
            {
                Tool = r.Tool.Name,
                r.MonthlyAmount,
                r.Provider,
                r.StartDate,
                r.EndDate,
                r.Note
            })
            .ToListAsync(cancellationToken);

        return new SpreadsheetSheet(
            ExportLabels.Get("sheet.rentalRates", english),
            [
                new(ExportLabels.Get("tool", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("monthlyAmount", english), SpreadsheetValueKind.Money),
                new(ExportLabels.Get("provider", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("startDate", english), SpreadsheetValueKind.Date),
                new(ExportLabels.Get("endDate", english), SpreadsheetValueKind.Date),
                new(ExportLabels.Get("note", english), SpreadsheetValueKind.Text)
            ],
            rows.Select(r => (IReadOnlyList<object?>)
            [
                r.Tool, r.MonthlyAmount, r.Provider, r.StartDate, r.EndDate, r.Note
            ]).ToList());
    }

}

// ---- stock -----------------------------------------------------------------

public sealed record ExportMaterialMovementsQuery : ExportQueryBase, IBranchExport, IRequest<ExportFile>
{
    public Guid? MaterialId { get; init; }

    public Guid? ProjectId { get; init; }

    /// <summary>Narrows the export to one business unit (poslovna jedinica).</summary>
    public Guid? BranchId { get; init; }
}

public class ExportMaterialMovementsQueryValidator
    : ExportQueryValidator<ExportMaterialMovementsQuery>;

public class ExportMaterialMovementsQueryHandler
    : IRequestHandler<ExportMaterialMovementsQuery, ExportFile>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpreadsheetWriter _writer;

    public ExportMaterialMovementsQueryHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService,
        ISpreadsheetWriter writer)
    {
        _context = context;
        _currentUserService = currentUserService;
        _writer = writer;
    }

    public async Task<ExportFile> Handle(
        ExportMaterialMovementsQuery request,
        CancellationToken cancellationToken)
    {
        if (!await FinanceRules.CanSeeSpendingAsync(_context, _currentUserService, cancellationToken))
        {
            throw new ForbiddenAccessException("You may not export stock movements.");
        }

        var english = ExportLabels.IsEnglish(request.Language);

        var query = _context.MaterialMovements
            .AsNoTracking()
            .InBranch(request.BranchId)
            .Where(m => m.OccurredOn >= request.From && m.OccurredOn <= request.To);

        if (request.MaterialId is { } materialId)
        {
            query = query.Where(m => m.MaterialId == materialId);
        }

        if (request.ProjectId is { } projectId)
        {
            query = query.Where(m => m.ProjectId == projectId);
        }

        var rows = await query
            .OrderBy(m => m.OccurredOn)
            .ThenBy(m => m.CreatedAt)
            .Select(m => new
            {
                m.OccurredOn,
                Material = m.Material.Name,
                m.Material.Unit,
                m.Kind,
                m.Quantity,
                m.UnitPrice,
                Project = m.Project != null ? m.Project.Name : null,
                RecordedBy = m.RecordedByUser != null ? m.RecordedByUser.Email : null,
                m.Note,
                Branch = m.Project != null && m.Project.Branch != null ? m.Project.Branch.Name : null
            })
            .ToListAsync(cancellationToken);

        var sheet = new SpreadsheetSheet(
            ExportLabels.Get("sheet.materialMovements", english),
            [
                new(ExportLabels.Get("date", english), SpreadsheetValueKind.Date),
                new(ExportLabels.Get("material", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("kind", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("quantity", english), SpreadsheetValueKind.Quantity),
                new(ExportLabels.Get("unit", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("unitPrice", english), SpreadsheetValueKind.Money),
                new(ExportLabels.Get("value", english), SpreadsheetValueKind.Money),
                new(ExportLabels.Get("project", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("recordedBy", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("note", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("branch", english), SpreadsheetValueKind.Text)
            ],
            rows.Select(r => (IReadOnlyList<object?>)
            [
                r.OccurredOn,
                r.Material,
                r.Kind.ToString(),
                r.Quantity,
                r.Unit,
                r.UnitPrice,
                // Absolute, because a correction's quantity can be negative
                // and a negative value is not something anyone wants summed.
                r.UnitPrice is { } price ? price * Math.Abs(r.Quantity) : null,
                r.Project,
                r.RecordedBy,
                r.Note,
                r.Branch
            ]).ToList());

        return _writer.Render(sheet, "stock-movements", request);
    }
}

// ---- absences ----------------------------------------------------------

/// <summary>
/// Time off over a period, row by row.
/// </summary>
/// <remarks>
/// No extra role check: the route already requires <c>ForemanAndAbove</c>,
/// and every one of those roles sees every employee's leave on the list
/// screen too — only a worker is narrowed to their own, and a worker cannot
/// reach this endpoint at all.
/// </remarks>
public sealed record ExportAbsencesQuery : ExportQueryBase, IRequest<ExportFile>
{
    public Guid? EmployeeId { get; init; }

    public AbsenceStatus? Status { get; init; }

    public AbsenceType? Type { get; init; }
}

public class ExportAbsencesQueryValidator : ExportQueryValidator<ExportAbsencesQuery>;

public class ExportAbsencesQueryHandler : IRequestHandler<ExportAbsencesQuery, ExportFile>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ISpreadsheetWriter _writer;

    public ExportAbsencesQueryHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService,
        IDateTimeProvider dateTimeProvider,
        ISpreadsheetWriter writer)
    {
        _context = context;
        _currentUserService = currentUserService;
        _dateTimeProvider = dateTimeProvider;
        _writer = writer;
    }

    public async Task<ExportFile> Handle(
        ExportAbsencesQuery request,
        CancellationToken cancellationToken)
    {
        var english = ExportLabels.IsEnglish(request.Language);

        // Overlap, not containment, matching the list screen: a stretch of
        // leave that started before the window but runs into it belongs here.
        var query = _context.Absences
            .AsNoTracking()
            .Where(a => a.EndDate >= request.From && a.StartDate <= request.To);

        var own = await ExportSiteScope.OwnAsync(_context, _currentUserService, _dateTimeProvider, cancellationToken);
        query = query.Narrow(own, _currentUserService.EmployeeId, _dateTimeProvider.Today);

        if (request.EmployeeId is { } employeeId)
        {
            query = query.Where(a => a.EmployeeId == employeeId);
        }

        if (request.Status is { } status)
        {
            query = query.Where(a => a.Status == status);
        }

        if (request.Type is { } type)
        {
            query = query.Where(a => a.Type == type);
        }

        var rows = await query
            .OrderBy(a => a.StartDate)
            .Select(a => new
            {
                Employee = a.Employee.FirstName + " " + a.Employee.LastName,
                IsContractor = a.Employee.Type == EmployeeType.Subcontractor,
                a.Type,
                a.Status,
                a.StartDate,
                a.EndDate,
                DayCount = a.EndDate.DayNumber - a.StartDate.DayNumber + 1,
                a.Reason,
                RequestedBy = a.RequestedByUser != null ? a.RequestedByUser.Email : null,
                ReviewedBy = a.ReviewedByUser != null ? a.ReviewedByUser.Email : null,
                a.ReviewNote
            })
            .ToListAsync(cancellationToken);

        var sheet = new SpreadsheetSheet(
            ExportLabels.Get("sheet.absences", english),
            [
                new(ExportLabels.Get("employee", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("absenceType", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("status", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("startDate", english), SpreadsheetValueKind.Date),
                new(ExportLabels.Get("endDate", english), SpreadsheetValueKind.Date),
                new(ExportLabels.Get("days", english), SpreadsheetValueKind.Integer),
                new(ExportLabels.Get("reason", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("requestedBy", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("reviewedBy", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("note", english), SpreadsheetValueKind.Text)
            ],
            rows.Select(r => (IReadOnlyList<object?>)
            [
                r.Employee,
                r.Type.ToString(),
                r.Status.ToString(),
                r.StartDate,
                r.EndDate,
                r.DayCount,
                r.Reason,
                r.RequestedBy,
                r.ReviewedBy,
                r.ReviewNote
            ]).ToList(),
            ContractorCells: ContractorMarks.Of(rows.Select(r => r.IsContractor)));

        return _writer.Render(sheet, "absences", request);
    }
}

// ---- finance entries -----------------------------------------------------

public sealed record ExportFinanceEntriesQuery : ExportQueryBase, IBranchExport, IRequest<ExportFile>
{
    public Guid? EmployeeId { get; init; }

    public Guid? ProjectId { get; init; }

    public FinanceEntryKind? Kind { get; init; }

    /// <summary>Narrows the export to one business unit (poslovna jedinica).</summary>
    public Guid? BranchId { get; init; }

    /// <summary>
    /// With a business unit chosen: whose hours and pay count for it — those worked on its sites
    /// (<see cref="BranchBasis.Site"/>, the default) or those of the people it employs on the day
    /// (<see cref="BranchBasis.Employer"/>).
    /// </summary>
    public BranchBasis Basis { get; init; }
}

public class ExportFinanceEntriesQueryValidator : ExportQueryValidator<ExportFinanceEntriesQuery>;

public class ExportFinanceEntriesQueryHandler
    : IRequestHandler<ExportFinanceEntriesQuery, ExportFile>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpreadsheetWriter _writer;

    public ExportFinanceEntriesQueryHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService,
        ISpreadsheetWriter writer)
    {
        _context = context;
        _currentUserService = currentUserService;
        _writer = writer;
    }

    public async Task<ExportFile> Handle(
        ExportFinanceEntriesQuery request,
        CancellationToken cancellationToken)
    {
        // Same tier as pay rates: this is somebody's wage, not site spending.
        if (!await FinanceRules.CanSeePayAsync(_context, _currentUserService, cancellationToken))
        {
            throw new ForbiddenAccessException("You may not export pay entries.");
        }

        var english = ExportLabels.IsEnglish(request.Language);

        var query = _context.FinanceEntries
            .AsNoTracking()
            .InBranch(request.BranchId, request.Basis)
            .Where(e => e.OccurredOn >= request.From && e.OccurredOn <= request.To);

        if (request.EmployeeId is { } employeeId)
        {
            query = query.Where(e => e.EmployeeId == employeeId);
        }

        if (request.ProjectId is { } projectId)
        {
            query = query.Where(e => e.ProjectId == projectId);
        }

        if (request.Kind is { } kind)
        {
            query = query.Where(e => e.Kind == kind);
        }

        var rows = await query
            .OrderBy(e => e.OccurredOn)
            .ThenBy(e => e.CreatedAt)
            .Select(e => new
            {
                Employee = e.Employee.FirstName + " " + e.Employee.LastName,
                IsContractor = e.Employee.Type == EmployeeType.Subcontractor,
                e.Kind,
                e.Amount,
                e.OccurredOn,
                Project = e.Project != null ? e.Project.Name : null,
                e.HoursWorked,
                e.Note,
                RecordedBy = e.RecordedByUser != null ? e.RecordedByUser.Email : null,
                Branch = e.Branch != null
                    ? e.Branch.Name
                    : e.Project != null && e.Project.Branch != null ? e.Project.Branch.Name : null
            })
            .ToListAsync(cancellationToken);

        var sheet = new SpreadsheetSheet(
            ExportLabels.Get("sheet.financeEntries", english),
            [
                new(ExportLabels.Get("employee", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("kind", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("amount", english), SpreadsheetValueKind.Money),
                new(ExportLabels.Get("date", english), SpreadsheetValueKind.Date),
                new(ExportLabels.Get("project", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("hours", english), SpreadsheetValueKind.Quantity),
                new(ExportLabels.Get("note", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("recordedBy", english), SpreadsheetValueKind.Text),
                new(ExportLabels.Get("branch", english), SpreadsheetValueKind.Text)
            ],
            rows.Select(r => (IReadOnlyList<object?>)
            [
                r.Employee,
                r.Kind.ToString(),
                r.Amount,
                r.OccurredOn,
                r.Project,
                r.HoursWorked,
                r.Note,
                r.RecordedBy,
                r.Branch
            ]).ToList(),
            ContractorCells: ContractorMarks.Of(rows.Select(r => r.IsContractor)));

        return _writer.Render(sheet, "finance-entries", request);
    }
}
