using ScratchBankATM.Domain.Events;
using ScratchBankATM.Domain.Repository;
using ScratchBankATM.Domain.ValueObjects;

namespace ScratchBankATM.Infrastructure.EventStore;

/// <summary>
/// Concrete implementation of an event stream
/// </summary>
public class EventStream : IEventStream
{
    private readonly List<DomainEvent> _events;

    public StreamId StreamId { get; }
    public int Version { get; }
    public IReadOnlyList<DomainEvent> Events => _events.AsReadOnly();

    /// <summary>
    /// Creates a new event stream
    /// </summary>
    public static EventStream Create(StreamId streamId, IEnumerable<DomainEvent> events)
    {
        return new EventStream(streamId, events);
    }

    private EventStream(StreamId streamId, IEnumerable<DomainEvent> events)
    {
        StreamId = streamId ?? throw new ArgumentNullException(nameof(streamId));
        _events = events?.ToList() ?? new List<DomainEvent>();

        // Version is the version of the last event, or -1 if no events
        Version = _events.Count != 0 ? _events.Max(e => e.Version) : -1;
    }
}