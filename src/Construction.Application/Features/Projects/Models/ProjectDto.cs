using System.Linq.Expressions;
using Construction.Domain.Entities;

namespace Construction.Application.Features.Projects.Models;

public class ProjectDto
{
    public Guid Id { get; init; }

    public string Name { get; init; } = null!;

    public string? Description { get; init; }

    public Guid? CustomerId { get; init; }

    public string? CustomerName { get; init; }

    /// <summary>The customer's country (two letters), not the site's.</summary>
    public string? CustomerCountryCode { get; init; }

    public Guid? BranchId { get; init; }

    public string? BranchName { get; init; }

    public string? BranchColor { get; init; }

    public Guid? ParentProjectId { get; init; }

    public string? ParentProjectName { get; init; }

    /// <summary>"Main" when this project has no parent, "Sub" otherwise.</summary>
    public string Kind { get; init; } = null!;

    /// <summary>How many sub-projects this project has. Always 0 for a Sub project.</summary>
    public int SubProjectCount { get; init; }

    public string? Address { get; init; }

    public string? SiteContactPhone { get; set; }

    public double? Latitude { get; init; }

    public double? Longitude { get; init; }

    /// <summary>ISO 3166-1 alpha-2 — which country's holiday calendar applies here.</summary>
    public string? CountryCode { get; init; }

    /// <summary>The site's expected daily clock-in time, in UTC, if one is set.</summary>
    public TimeOnly? ShiftStartTime { get; init; }

    public bool WorksSaturdays { get; init; }

    public bool WorksSundays { get; init; }

    public DateOnly? StartDate { get; init; }

    public DateOnly? EndDate { get; init; }

    public string Status { get; init; } = null!;

    /// <summary>The agreed contract sum. Money: filled only for callers with the finance grant, null for everybody else.</summary>
    public decimal? ContractValue { get; set; }

    /// <summary>What the client is charged per hour. Money: filled only for callers with the finance grant.</summary>
    public decimal? ClientHourlyRate { get; set; }

    /// <summary>"Hourly", "FlatRate" or "Measured": how the client is billed.</summary>
    public string BillingMode { get; init; } = "Hourly";

    public int EmployeeCount { get; init; }

    public DateTime CreatedAt { get; init; }

    public DateTime? UpdatedAt { get; init; }
}

/// <summary>
/// How a <see cref="Project"/> becomes an <see cref="ProjectDto"/>.
/// </summary>
/// <remarks>
/// One expression, used two ways: EF Core translates <see cref="Projection"/>
/// into the SELECT list of a query, and <see cref="ToDto"/> runs the same
/// expression compiled, in memory. See <c>EmployeeMapping</c> for why this
/// replaced AutoMapper.
/// </remarks>
public static class ProjectMapping
{
    public static readonly Expression<Func<Project, ProjectDto>> Projection = project =>
        new ProjectDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            CustomerId = project.CustomerId,
            CustomerName = project.Customer != null ? project.Customer.Name : null,
            CustomerCountryCode = project.Customer != null ? project.Customer.CountryCode : null,
            BranchId = project.BranchId,
            BranchName = project.Branch != null ? project.Branch.Name : null,
            BranchColor = project.Branch != null ? project.Branch.Color : null,
            ParentProjectId = project.ParentProjectId,
            ParentProjectName = project.ParentProject != null ? project.ParentProject.Name : null,
            Kind = project.ParentProjectId == null ? "Main" : "Sub",
            SubProjectCount = project.SubProjects.Count,
            Address = project.Address,
            SiteContactPhone = project.SiteContactPhone,
            Latitude = project.Latitude,
            Longitude = project.Longitude,
            CountryCode = project.CountryCode,
            ShiftStartTime = project.ShiftStartTime,
            WorksSaturdays = project.WorksSaturdays,
            WorksSundays = project.WorksSundays,
            StartDate = project.StartDate,
            EndDate = project.EndDate,
            Status = project.Status.ToString(),
            ContractValue = project.ContractValue,
            ClientHourlyRate = project.ClientHourlyRate,
            BillingMode = project.BillingMode.ToString(),
            // Open-ended assignments only — see the note in
            // EmployeeDetailMapping.Projection (Features/Employees/Models).
            EmployeeCount = project.EmployeeAssignments.Count(a => a.EndDate == null),
            CreatedAt = project.CreatedAt,
            UpdatedAt = project.UpdatedAt,
        };

    private static readonly Func<Project, ProjectDto> Compiled = Projection.Compile();

    /// <summary>Maps a record already in memory.</summary>
    public static ProjectDto ToDto(Project project) => Compiled(project);
}
