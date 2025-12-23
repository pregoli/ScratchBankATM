namespace ScratchBankATM.Domain.ValueObjects;

/// <summary>
/// Represents a unique identifier for an event stream
/// </summary>
public record StreamId
{
    public Guid AggregateId { get; }
    public string AggregateType { get; }

    public string Value => $"{AggregateType}-{AggregateId}";

    private StreamId(string aggregateType, Guid aggregateId)
    {
        if (string.IsNullOrWhiteSpace(aggregateType))
            throw new ArgumentException("Aggregate type cannot be empty", nameof(aggregateType));

        if (aggregateId == Guid.Empty)
            throw new ArgumentException("Aggregate ID cannot be empty", nameof(aggregateId));

        AggregateType = aggregateType;
        AggregateId = aggregateId;
    }

    public static StreamId ForAggregate<T>(Guid aggregateId) where T : AggregateRoot
    {
        return new StreamId(typeof(T).Name, aggregateId);
    }
}