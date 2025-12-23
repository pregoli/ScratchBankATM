using ScratchBankATM.Domain.Events;

namespace ScratchBankATM.Domain;

public abstract class AggregateRoot
{
    private readonly List<DomainEvent> _uncommittedEvents = [];

    public Guid Id { get; protected set; }
    public int Version { get; protected set; } = -1;

    public IReadOnlyCollection<DomainEvent> GetUncommittedEvents() => _uncommittedEvents.AsReadOnly();

    public void ClearUncommittedEvents() => _uncommittedEvents.Clear();

    protected void AddEvent(DomainEvent @event)
    {
        var eventWithVersion = @event with { Version = Version + 1 };
        _uncommittedEvents.Add(eventWithVersion);
        ApplyEvent(eventWithVersion);
    }

    public void ApplyEvent(DomainEvent @event)
    {
        Version = @event.Version;
        ((dynamic)this).Apply((dynamic)@event);
    }

    // <summary>
    /// Rehydrates the aggregate from a sequence of events
    /// </summary>
    /// <param name="events">Events to apply in chronological order</param>
    public static T ReplayEvents<T>(IEnumerable<DomainEvent> events) where T : AggregateRoot
    {
        var aggregate = (T)Activator.CreateInstance(typeof(T), nonPublic: true)!;
        foreach (var @event in events)
        {
            aggregate.ApplyEvent(@event);
        }
        aggregate.ClearUncommittedEvents();
        return aggregate;
    }
}