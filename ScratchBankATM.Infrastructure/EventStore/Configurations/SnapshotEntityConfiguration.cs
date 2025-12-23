using ScratchBankATM.Infrastructure.EventStore.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ScratchBankATM.Infrastructure.EventStore.Configurations;

public class SnapshotEntityConfiguration : IEntityTypeConfiguration<SnapshotEntity>
{
    public void Configure(EntityTypeBuilder<SnapshotEntity> builder)
    {
        builder.ToTable("Snapshots");  // Generic table name!

        builder.HasKey(s => s.Id);

        builder.Property(s => s.AggregateId)
            .IsRequired();

        builder.Property(s => s.AggregateType)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(s => s.Version)
            .IsRequired();

        builder.Property(s => s.SnapshotData)
            .IsRequired();

        builder.Property(s => s.SnapshotType)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(s => s.CreatedAtUtc)
            .IsRequired();

        // Unique constraint - only one snapshot per aggregate+version
        builder.HasIndex(s => new { s.AggregateType, s.AggregateId, s.Version })
            .IsUnique()
            .HasDatabaseName("IX_Snapshots_Stream_Version");

        // Index for finding latest snapshot for an aggregate
        builder.HasIndex(s => new { s.AggregateType, s.AggregateId })
            .HasDatabaseName("IX_Snapshots_Stream");

        // Index for maintenance queries (cleanup old snapshots)
        builder.HasIndex(s => s.CreatedAtUtc)
            .HasDatabaseName("IX_Snapshots_CreatedAt");
    }
}