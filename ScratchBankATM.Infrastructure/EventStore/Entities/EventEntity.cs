using ScratchBankATM.Domain.ValueObjects;

namespace ScratchBankATM.Infrastructure.EventStore.Entities;

public class EventEntity
{
    private EventEntity() { }

    public static EventEntity Create(
        Guid id,
        StreamId streamId,
        string eventType,
        int version,
        string eventData,
        DateTime occurredAtUtc)
    {
        return new EventEntity
        {
            Id = id,
            AggregateId = streamId.AggregateId,
            AggregateType = streamId.AggregateType,
            EventType = eventType,
            Version = version,
            EventData = eventData,
            OccurredAtUtc = occurredAtUtc
        };
    }

    public Guid Id { get; private set; }
    public Guid AggregateId { get; private set; }
    public string AggregateType { get; private set; } = string.Empty;
    public string EventType { get; private set; } = string.Empty;
    public int Version { get; private set; }
    public string EventData { get; private set; } = string.Empty;
    public DateTime OccurredAtUtc { get; private set; }
}