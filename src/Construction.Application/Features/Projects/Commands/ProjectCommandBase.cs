using Construction.Domain.Enums;
using FluentValidation;

namespace Construction.Application.Features.Projects.Commands;

/// <summary>
/// Shared payload for creating and updating a project, so the field rules
/// exist exactly once.
/// </summary>
public abstract record ProjectCommandBase
{
    public string Name { get; init; } = null!;

    public string? Description { get; init; }

    public Guid? CustomerId { get; init; }

    /// <summary>
    /// The business unit (poslovna jedinica) this project belongs to. For a sub-project it is
    /// always taken from the parent, regardless of what was sent.
    /// </summary>
    public Guid? BranchId { get; init; }

    /// <summary>
    /// Set to make this project a sub-project of another. The parent must
    /// itself be a Main project — hierarchy is only ever two levels deep.
    /// When set, the customer is always taken from the parent, regardless of
    /// what <see cref="CustomerId"/> was sent.
    /// </summary>
    public Guid? ParentProjectId { get; init; }

    public string? Address { get; init; }

    /// <summary>Phone of the person in charge on the site.</summary>
    public string? SiteContactPhone { get; init; }

    public double? Latitude { get; init; }

    public double? Longitude { get; init; }

    /// <summary>ISO 3166-1 alpha-2 (e.g. "BA") — which country's holiday calendar applies here.</summary>
    public string? CountryCode { get; init; }

    /// <summary>The site's expected daily clock-in time, in UTC, if one is set.</summary>
    public TimeOnly? ShiftStartTime { get; init; }

    /// <summary>The crew works Saturdays on this site.</summary>
    public bool WorksSaturdays { get; init; }

    /// <summary>The crew works Sundays on this site.</summary>
    public bool WorksSundays { get; init; }

    public DateOnly? StartDate { get; init; }

    public DateOnly? EndDate { get; init; }

    public ProjectStatus Status { get; init; } = ProjectStatus.Planned;

    /// <summary>How the client is billed: by the hour (default), a fixed sum, or measured work.</summary>
    public ProjectBillingMode BillingMode { get; init; } = ProjectBillingMode.Hourly;

    /// <summary>The total agreed value of the contract, if one has been set.</summary>
    public decimal? ContractValue { get; init; }

    /// <summary>What the client is charged per hour; offered as the client's price in the monthly settlement.</summary>
    public decimal? ClientHourlyRate { get; init; }
}

public abstract class ProjectCommandBaseValidator<T> : AbstractValidator<T>
    where T : ProjectCommandBase
{
    protected ProjectCommandBaseValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Project name is required.")
            .MaximumLength(256);

        RuleFor(x => x.Description)
            .MaximumLength(4000);

        RuleFor(x => x.Address)
            .MaximumLength(512);

        RuleFor(x => x.SiteContactPhone)
            .MaximumLength(64);

        RuleFor(x => x.CountryCode)
            .Length(2).WithMessage("Use the two-letter country code (ISO 3166-1 alpha-2).")
            .When(x => x.CountryCode is not null);

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90).WithMessage("Latitude must be between -90 and 90.")
            .When(x => x.Latitude is not null);

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180).WithMessage("Longitude must be between -180 and 180.")
            .When(x => x.Longitude is not null);

        RuleFor(x => x)
            .Must(x => x.Latitude is null == x.Longitude is null)
            .WithMessage("Latitude and longitude must be provided together.")
            .OverridePropertyName(nameof(ProjectCommandBase.Latitude));

        RuleFor(x => x.EndDate)
            .GreaterThanOrEqualTo(x => x.StartDate!.Value)
            .WithMessage("End date must not be before the start date.")
            .When(x => x.StartDate is not null && x.EndDate is not null);

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Status is not a valid project status.");

        RuleFor(x => x.BillingMode)
            .IsInEnum().WithMessage("Billing mode is not valid.");

        RuleFor(x => x.ContractValue)
            .GreaterThanOrEqualTo(0).WithMessage("Contract value cannot be negative.")
            .When(x => x.ContractValue is not null);

        RuleFor(x => x.ClientHourlyRate)
            .GreaterThanOrEqualTo(0).WithMessage("The hourly price cannot be negative.")
            .LessThan(100000).WithMessage("That hourly price is too large.")
            .When(x => x.ClientHourlyRate is not null);
    }
}
