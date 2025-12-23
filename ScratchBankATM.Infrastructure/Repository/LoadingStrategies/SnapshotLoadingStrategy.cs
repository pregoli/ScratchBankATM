using ScratchBankATM.Application.Interfaces;
using ScratchBankATM.Domain;
using ScratchBankATM.Domain.Aggregate;
using ScratchBankATM.Domain.Repository;
using ScratchBankATM.Domain.Snapshots;
using ScratchBankATM.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace ScratchBankATM.Infrastructure.Repository.LoadingStrategies;

public class SnapshotLoadingStrategy : IAggregateLoadingStrategy<BankAccount>
{
    private readonly IEventStore _eventStore;
    private readonly ISnapshotStore _snapshotStore;
    private readonly ILogger<SnapshotLoadingStrategy> _logger;

    public SnapshotLoadingStrategy(
        IEventStore eventStore,
        ISnapshotStore snapshotStore,
        ILogger<SnapshotLoadingStrategy> logger)
    {
        _eventStore = eventStore;
        _snapshotStore = snapshotStore;
        _logger = logger;
    }

    public async Task<BankAccount?> LoadAsync(StreamId streamId)
    {
        // Try to get latest snapshot
        var (aggregate, fromVersion) = await TryRestoreFromSnapshotAsync(streamId.AggregateId);

        // Get events after snapshot
        var partialStream = await _eventStore.GetPartialStreamAsync(streamId, fromVersion);

        if (!partialStream.Exists && aggregate is null)
            return null;

        if (aggregate == null)
        {
            // No snapshot - replay all events
            _logger.LogInformation("No snapshot found, replaying all {EventCount} events",
                partialStream.Events.Count);
            return AggregateRoot.ReplayEvents<BankAccount>(partialStream.Events);
        }

        // Apply remaining events to snapshot
        _logger.LogInformation("Applying {EventCount} events to snapshot at version {Version}",
            partialStream.Events.Count, fromVersion);

        foreach (var @event in partialStream.Events)
        {
            aggregate.ApplyEvent(@event);
        }

        return aggregate;
    }

    public bool SupportsType<TAggregate>() where TAggregate : AggregateRoot
    {
        return typeof(TAggregate) == typeof(BankAccount);
    }

    private async Task<(BankAccount? aggregate, int fromVersion)> TryRestoreFromSnapshotAsync(Guid aggregateId)
    {
        var snapshotData = await _snapshotStore.GetLatestSnapshotAsync<BankAccountSnapshot>(aggregateId);
        if (!snapshotData.HasValue)
            return (null, -1);

        var (snapshot, version) = snapshotData.Value;
        var aggregate = BankAccount.RestoreFromSnapshot(snapshot!);

        _logger.LogDebug("Restored from snapshot at version {Version}", version);
        return (aggregate, version);
    }
}
