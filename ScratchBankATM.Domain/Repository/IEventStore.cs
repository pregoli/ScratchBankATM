using ScratchBankATM.Domain.Events;
using ScratchBankATM.Domain.ValueObjects;

namespace ScratchBankATM.Domain.Repository;

public interface IEventStore
{
    /// <summary>
    /// Gets a complete event stream for an aggregate
    /// </summary>
    /// <param name="streamId">The stream identifier</param>
    /// <returns>The event stream, or empty stream if not found</returns>
    Task<IEventStream> GetStreamAsync(StreamId streamId);

    /// <summary>
    /// Gets a partial event stream starting after a specific version
    /// Used for loading events after a snapshot
    /// </summary>
    /// <param name="streamId">The stream identifier</param>
    /// <param name="afterVersion">Load events after this version</param>
    /// <returns>The partial event stream</returns>
    Task<IEventStream> GetPartialStreamAsync(StreamId streamId, int afterVersion);

    /// <summary>
    /// Save uncommitted events for an aggregate to its stream
    /// </summary>
    /// <typeparam name="T">Aggregate type</typeparam>
    /// <param name="streamId">The stream identifier</param>
    /// <param name="aggregate">The aggregate with uncommitted events</param>
    Task AppendAsync<T>(StreamId streamId, T aggregate, IReadOnlyCollection<DomainEvent> uncommittedEvents) where T : AggregateRoot;
}