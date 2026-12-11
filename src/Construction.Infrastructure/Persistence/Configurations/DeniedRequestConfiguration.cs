using Construction.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Construction.Infrastructure.Persistence.Configurations;

public class DeniedRequestConfiguration : IEntityTypeConfiguration<DeniedRequest>
{
    public void Configure(EntityTypeBuilder<DeniedRequest> builder)
    {
        builder.ToTable("denied_requests");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Method).HasMaxLength(10).IsRequired();
        builder.Property(d => d.Route).HasMaxLength(200).IsRequired();
        builder.Property(d => d.IpAddress).HasMaxLength(64);
        builder.Property(d => d.Reason).HasMaxLength(300);

        builder.HasIndex(d => d.OccurredAt);
        builder.HasIndex(d => new { d.UserId, d.OccurredAt });
    }
}
