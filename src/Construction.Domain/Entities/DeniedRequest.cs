namespace Construction.Domain.Entities;

/// <summary>
/// One request a signed-in account made and was refused (403): who, what and when. Append-only, purged after
/// <c>Retention:DeniedRequestDays</c>. Visible to SuperAdmin only.
/// </summary>
public class DeniedRequest
{
    public long Id { get; set; }

    /// <summary>No foreign key: the record outlives the account.</summary>
    public Guid UserId { get; set; }

    public DateTime OccurredAt { get; set; }

    public string Method { get; set; } = null!;

    /// <summary>The route pattern, such as <c>users/{id:guid}</c>: no ids, no query string.</summary>
    public string Route { get; set; } = null!;

    public string? IpAddress { get; set; }

    /// <summary>Why it was refused, in the server's own words. Null on records made before it was kept.</summary>
    public string? Reason { get; set; }

    /// <summary>Already part of a notice to the Super Admins.</summary>
    public bool Alerted { get; set; }
}
