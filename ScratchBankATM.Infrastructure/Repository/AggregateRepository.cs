using ScratchBankATM.Application.Interfaces;
using ScratchBankATM.Domain;
using ScratchBankATM.Domain.Aggregate;
using ScratchBankATM.Domain.Repository;
using ScratchBankATM.Domain.ValueObjects;
using ScratchBankATM.Infrastructure.EventStore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ScratchBankATM.Infrastructure.Repository;

public class AggregateRepository(
    IEventStore eventStore,
    ISnapshotStore snapshotStore,
    ISnapshotPolicy snapshotPolicy,
    IIntegrationEventPublisher integrationEventPublisher,
    IAggregateLoadingStrategyFactory strategyFactory,
    EventStoreDbContext dbContext,
    ILogger<AggregateRepository> logger) : IAggregateRepository
{
    private readonly IEventStore _eventStore = eventStore;
    private readonly ISnapshotStore _snapshotStore = snapshotStore;
    private readonly ISnapshotPolicy _snapshotPolicy = snapshotPolicy;
    private readonly IIntegrationEventPublisher _integrationEventPublisher = integrationEventPublisher;
    private readonly IAggregateLoadingStrategyFactory _strategyFactory = strategyFactory;
    private readonly EventStoreDbContext _dbContext = dbContext;
    private readonly ILogger<AggregateRepository> _logger = logger;

    public async Task<T?> GetByIdAsync<T>(Guid aggregateId) where T : AggregateRoot
    {
        var streamId = StreamId.ForAggregate<T>(aggregateId);
        var strategy = _strategyFactory.GetStrategy<T>();
        return await strategy.LoadAsync(streamId);
    }

    public async Task SaveAsync<T>(T aggregate) where T : AggregateRoot
    {
        var uncommittedEvents = aggregate.GetUncommittedEvents().ToList();
        if (uncommittedEvents.Count == 0)
        {
            return;
        }

        var streamId = StreamId.ForAggregate<T>(aggregate.Id);

        var strategy = _dbContext.Database.CreateExecutionStrategy();

        await strategy.ExecuteAsync(async () =>
        {
            _dbContext.ChangeTracker.Clear();

            await using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                await _eventStore.AppendAsync(streamId, aggregate, uncommittedEvents);

                if (_snapshotPolicy.ShouldCreateSnapshot(aggregate))
                {
                    await CreateSnapshotAsync(aggregate);
                    await _snapshotStore.CleanupOldSnapshotsAsync(aggregate.Id);
                }

                await _integrationEventPublisher.PublishFromDomainEventsAsync(uncommittedEvents);

                await _dbContext.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation("Successfully saved stream {StreamId} to version {Version}",
                    streamId.Value, aggregate.Version);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving stream {StreamId}: {ErrorMessage}",
                    streamId.Value, ex.Message);

                await transaction.RollbackAsync();
                _dbContext.ChangeTracker.Clear();
                throw;
            }
        });
    }

    private async Task CreateSnapshotAsync<T>(T aggregate) where T : AggregateRoot
    {
        if (aggregate is BankAccount bankAccount)
        {
            var snapshot = bankAccount.CreateSnapshot();
            await _snapshotStore.SaveSnapshotAsync(aggregate.Id, snapshot, aggregate.Version);
        }
    }
}