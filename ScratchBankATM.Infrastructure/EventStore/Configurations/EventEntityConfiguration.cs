using ScratchBankATM.Infrastructure.EventStore.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ScratchBankATM.Infrastructure.EventStore.Configurations;

public class EventEntityConfiguration : IEntityTypeConfiguration<EventEntity>
{
    public void Configure(EntityTypeBuilder<EventEntity> builder)
    {
        builder.ToTable("Events");  // Generic table name!

        builder.HasKey(e => e.Id);

        builder.Property(e => e.AggregateId)
            .IsRequired();

        builder.Property(e => e.AggregateType)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(e => e.EventType)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(e => e.Version)
            .IsRequired();

        builder.Property(e => e.EventData)
            .IsRequired();

        builder.Property(e => e.OccurredAtUtc)
            .IsRequired();

        // Unique constraint on AggregateId + AggregateType + Version
        builder.HasIndex(e => new { e.AggregateType, e.AggregateId, e.Version })
            .IsUnique()
            .HasDatabaseName("IX_Events_Stream_Version");

        // Index for querying by aggregate type (category streams)
        builder.HasIndex(e => e.AggregateType)
            .HasDatabaseName("IX_Events_AggregateType");

        // Index for querying specific aggregates (Stream)
        builder.HasIndex(e => new { e.AggregateType, e.AggregateId })
            .HasDatabaseName("IX_Events_Stream");

        // Index for event type queries
        builder.HasIndex(e => e.EventType)
            .HasDatabaseName("IX_Events_EventType");

        // Index for temporal queries
        builder.HasIndex(e => e.OccurredAtUtc)
            .HasDatabaseName("IX_Events_OccurredAt");

        // Composite index for complex queries
        builder.HasIndex(e => new { e.AggregateType, e.EventType, e.OccurredAtUtc })
            .HasDatabaseName("IX_Events_Type_Event_Time");
    }
}