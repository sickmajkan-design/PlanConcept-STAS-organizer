using Construction.Domain.Common;

namespace Construction.Domain.Entities;

public enum DiaryStatus
{
    Draft = 0,
    Locked = 1,
}

public enum DiaryWeather
{
    Sunny = 0,
    Cloudy = 1,
    Rain = 2,
    Snow = 3,
}

public enum DiaryWorkType
{
    Rebar = 0,
    Masonry = 1,
    Concrete = 2,
    Formwork = 3,
    Excavation = 4,
    Plaster = 5,
}

public enum DiaryStallReason
{
    Weather = 0,
    Material = 1,
    Breakdown = 2,
    Customer = 3,
    Other = 4,
}

/// <summary>
/// The company's own work diary for one site and one day. It is not the legally prescribed construction diary.
/// Workers, hours and equipment are not typed in: they are read from shifts, the schedule and the equipment history,
/// and frozen in <see cref="Snapshot"/> when the day is locked.
/// </summary>
public class SiteDiaryDay : BaseEntity, ISoftDeletable, IAuditable
{
    public Guid ProjectId { get; set; }

    public Project Project { get; set; } = null!;

    /// <summary>The day by the company's clock.</summary>
    public DateOnly Date { get; set; }

    public string? WorkText { get; set; }

    public List<DiaryWorkType> WorkTypes { get; set; } = [];

    public DiaryWeather? Weather { get; set; }

    public string? MaterialNote { get; set; }

    public string? VisitorsNote { get; set; }

    public string? IncidentNote { get; set; }

    public DiaryStatus Status { get; set; } = DiaryStatus.Draft;

    public DateTime? LockedAt { get; set; }

    public Guid? LockedByUserId { get; set; }

    /// <summary>Why the day was last unlocked. Null when it was taken back right away by whoever locked it.</summary>
    public string? UnlockReason { get; set; }

    /// <summary>The numbers as they stood when the day was locked, as JSON. Null while it is a draft.</summary>
    public string? Snapshot { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAt { get; set; }

    public ICollection<SiteDiaryStall> Stalls { get; set; } = new List<SiteDiaryStall>();

    public ICollection<SiteDiaryPhoto> Photos { get; set; } = new List<SiteDiaryPhoto>();
}

public class SiteDiaryStall : BaseEntity
{
    public Guid DayId { get; set; }

    public SiteDiaryDay Day { get; set; } = null!;

    public DiaryStallReason Reason { get; set; }

    public int Minutes { get; set; }

    public string? Note { get; set; }
}

public class SiteDiaryPhoto : BaseEntity
{
    public Guid DayId { get; set; }

    public SiteDiaryDay Day { get; set; } = null!;

    /// <summary>Made up by the phone, so that sending the same picture again does not add a second one.</summary>
    public Guid ClientId { get; set; }

    public int SortOrder { get; set; }

    public string FileName { get; set; } = null!;

    public string ContentType { get; set; } = null!;

    public long SizeBytes { get; set; }

    public string StorageKey { get; set; } = null!;

    public DateTime? TakenAt { get; set; }

    public double? Latitude { get; set; }

    public double? Longitude { get; set; }

    public string? Caption { get; set; }

    public Guid? UploadedByUserId { get; set; }
}
