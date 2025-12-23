namespace ScratchBankATM.Infrastructure.EventStore.Entities;

public class SnapshotEntity
{
    private SnapshotEntity() { }

    public static SnapshotEntity Create(
        Guid id,
        Guid aggregateId,
        string aggregateType,
        int version,
        string snapshotData,
        string snapshotType,
        DateTime createdAtUtc)
    {
        return new SnapshotEntity
        {
            Id = id,
            AggregateId = aggregateId,
            AggregateType = aggregateType,
            Version = version,
            SnapshotData = snapshotData,
            SnapshotType = snapshotType,
            CreatedAtUtc = createdAtUtc
        };
    }

    public Guid Id { get; set; }
    public Guid AggregateId { get; set; }
    public string AggregateType { get; set; } = string.Empty;
    public int Version { get; set; }
    public string SnapshotData { get; set; } = string.Empty;
    public string SnapshotType { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}