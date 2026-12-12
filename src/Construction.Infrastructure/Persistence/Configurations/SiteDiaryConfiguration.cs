using Construction.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Construction.Infrastructure.Persistence.Configurations;

public class SiteDiaryDayConfiguration : IEntityTypeConfiguration<SiteDiaryDay>
{
    public void Configure(EntityTypeBuilder<SiteDiaryDay> builder)
    {
        builder.ToTable("site_diary_days");

        builder.HasKey(d => d.Id);

        builder.HasQueryFilter(d => !d.IsDeleted && !d.Project.IsDeleted);

        builder.Property(d => d.WorkText).HasMaxLength(4000);
        builder.Property(d => d.MaterialNote).HasMaxLength(2000);
        builder.Property(d => d.VisitorsNote).HasMaxLength(2000);
        builder.Property(d => d.IncidentNote).HasMaxLength(2000);
        builder.Property(d => d.UnlockReason).HasMaxLength(500);
        builder.Property(d => d.Snapshot).HasColumnType("jsonb");

        builder.HasOne(d => d.Project)
            .WithMany()
            .HasForeignKey(d => d.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        // One day per site, also when two people start it at the same moment.
        builder.HasIndex(d => new { d.ProjectId, d.Date }).IsUnique().HasFilter("\"IsDeleted\" = false");

        builder.Property<uint>("Version").IsRowVersion();
    }
}

public class SiteDiaryStallConfiguration : IEntityTypeConfiguration<SiteDiaryStall>
{
    public void Configure(EntityTypeBuilder<SiteDiaryStall> builder)
    {
        builder.ToTable("site_diary_stalls");

        builder.HasKey(s => s.Id);

        builder.HasQueryFilter(s => !s.Day.IsDeleted && !s.Day.Project.IsDeleted);

        builder.Property(s => s.Note).HasMaxLength(500);

        builder.HasOne(s => s.Day)
            .WithMany(d => d.Stalls)
            .HasForeignKey(s => s.DayId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class SiteDiaryPhotoConfiguration : IEntityTypeConfiguration<SiteDiaryPhoto>
{
    public void Configure(EntityTypeBuilder<SiteDiaryPhoto> builder)
    {
        builder.ToTable("site_diary_photos");

        builder.HasKey(p => p.Id);

        builder.HasQueryFilter(p => !p.Day.IsDeleted && !p.Day.Project.IsDeleted);

        builder.Property(p => p.FileName).HasMaxLength(512).IsRequired();
        builder.Property(p => p.ContentType).HasMaxLength(200).IsRequired();
        builder.Property(p => p.StorageKey).HasMaxLength(1000).IsRequired();
        builder.Property(p => p.Caption).HasMaxLength(200);

        builder.HasOne(p => p.Day)
            .WithMany(d => d.Photos)
            .HasForeignKey(p => p.DayId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => new { p.DayId, p.ClientId }).IsUnique();
        builder.HasIndex(p => new { p.UploadedByUserId, p.CreatedAt });
    }
}
