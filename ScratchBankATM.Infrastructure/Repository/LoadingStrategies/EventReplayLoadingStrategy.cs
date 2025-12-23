using ScratchBankATM.Application.Interfaces;
using ScratchBankATM.Domain;
using ScratchBankATM.Domain.Repository;
using ScratchBankATM.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace ScratchBankATM.Infrastructure.Repository.LoadingStrategies;

public class EventReplayLoadingStrategy<T> : IAggregateLoadingStrategy<T>
    where T : AggregateRoot
{
    private readonly IEventStore _eventStore;
    private readonly ILogger<EventReplayLoadingStrategy<T>> _logger;

    public EventReplayLoadingStrategy(
        IEventStore eventStore,
        ILogger<EventReplayLoadingStrategy<T>> logger)
    {
        _eventStore = eventStore;
        _logger = logger;
    }

    public async Task<T?> LoadAsync(StreamId streamId)
    {
        var stream = await _eventStore.GetStreamAsync(streamId);
        if (!stream.Exists)
        {
            _logger.LogDebug("No events found in stream {StreamId}", streamId.Value);
            return null;
        }

        return AggregateRoot.ReplayEvents<T>(stream.Events);
    }

    public bool SupportsType<TAggregate>() where TAggregate : AggregateRoot =>
        typeof(TAggregate) == typeof(T);
}
