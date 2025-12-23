using ScratchBankATM.Domain.Events;
using ScratchBankATM.Domain.ValueObjects;

namespace ScratchBankATM.Domain.Repository;

/// <summary>
/// Represents a stream of events for a single aggregate
/// </summary>
public interface IEventStream
{
    /// <summary>
    /// The unique identifier for this stream
    /// </summary>
    StreamId StreamId { get; }

    /// <summary>
    /// The current version of the stream (last event version)
    /// -1 means the stream doesn't exist yet
    /// </summary>
    int Version { get; }

    /// <summary>
    /// All events in the stream, ordered by version
    /// </summary>
    IReadOnlyList<DomainEvent> Events { get; }

    /// <summary>
    /// Checks if the stream exists (has any events)
    /// </summary>
    bool Exists => Version > -1;
}