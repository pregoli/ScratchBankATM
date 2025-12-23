using ScratchBankATM.Application.Dtos;
using ScratchBankATM.Application.Interfaces;
using ScratchBankATM.Application.Queries;
using ScratchBankATM.Domain.Aggregate;
using ScratchBankATM.Domain.Events;
using ScratchBankATM.Domain.Repository;
using ScratchBankATM.Domain.Snapshots;
using ScratchBankATM.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace ScratchBankATM.Infrastructure.Services;

public class BankAccountQueryService : IBankAccountQueryService
{
    private readonly IEventStore _eventStore;
    private readonly IProjectionStore _projectionStore;
    private readonly ISnapshotStore _snapshotStore;
    private readonly ILogger<BankAccountQueryService> _logger;

    public BankAccountQueryService(
        IEventStore eventStore,
        IProjectionStore projectionStore,
        ISnapshotStore snapshotStore,
        ILogger<BankAccountQueryService> logger)
    {
        _eventStore = eventStore;
        _projectionStore = projectionStore;
        _snapshotStore = snapshotStore;
        _logger = logger;
    }

    public async Task<BankAccountDto?> GetAccountBalanceAsync(
        GetBankAccountQuery query,
        QueryStrategy queryStrategy = QueryStrategy.Projection) =>
        queryStrategy switch
        {
            QueryStrategy.EventReplay => await GetByEventReplayAsync(query.AccountId),
            QueryStrategy.Projection => await GetByProjectionAsync(query.AccountId),
            QueryStrategy.Snapshot => await GetBySnapshotAsync(query.AccountId),
            _ => throw new NotSupportedException($"Query strategy {queryStrategy} is not yet implemented")
        };

    public async Task<IEnumerable<MonthlyCashFlowDto>> GetMonthlyCashFlowAsync(GetMonthlyCashFlowQuery query) =>
        await _projectionStore.GetBankAccountMonthlyCashFlowsAsync(query.AccountId, query.Year);

    public async Task<TransactionsListDto> GetTransactionsAsync(GetBankAccountTransactionsQuery query)
    {
        var streamId = StreamId.ForAggregate<BankAccount>(query.AccountId);

        var stream = await _eventStore.GetStreamAsync(streamId);
        if (!stream.Exists)
            return new TransactionsListDto(
                query.AccountId,
                AccountNumber: string.Empty,
                Transactions: new List<TransactionDto>()
            );

        var transactions = stream.Events
            .Where(e => e is MoneyDepositedEvent or CashWithdrawnEvent)
            .Select(e => e switch
            {
                MoneyDepositedEvent deposit => new TransactionDto(
                    deposit.Id,
                    deposit.Timestamp,
                    "Deposit",
                    deposit.Amount,
                    deposit.NewBalance,
                    deposit.Version),

                CashWithdrawnEvent withdrawal => new TransactionDto(
                    withdrawal.Id,
                    withdrawal.Timestamp,
                    "Withdrawal",
                    withdrawal.Amount,
                    withdrawal.NewBalance,
                    withdrawal.Version),

                _ => throw new InvalidOperationException("Unknown event type")
            })
            .OrderByDescending(t => t.Timestamp)
            .ToList();

        return new TransactionsListDto(
            stream.StreamId.AggregateId,
            stream.Events.OfType<BankAccountCreatedEvent>().FirstOrDefault()!.AccountNumber,
            transactions
        );
    }

    public async Task<BankAccountAuditListDto> GetAuditAsync(GetBankAccountAuditQuery query)
    {
        var streamId = StreamId.ForAggregate<BankAccount>(query.AccountId);

        var stream = await _eventStore.GetStreamAsync(streamId);
        if (!stream.Exists)
            return new BankAccountAuditListDto(
                query.AccountId,
                AccountNumber: string.Empty,
                AuditLogs: []
            );

        var createdEvent = stream.Events.OfType<BankAccountCreatedEvent>().FirstOrDefault();
        var accountNumber = createdEvent?.AccountNumber ?? string.Empty;

        var auditLogs = stream.Events
            .Select(domainEvent => new BankAccountAuditDto(
                domainEvent.Id,
                domainEvent.Timestamp,
                domainEvent.GetType().Name,
                domainEvent.Version))
            .OrderByDescending(auditLog => auditLog.Timestamp)
            .ToList();

        return new BankAccountAuditListDto(
            stream.StreamId.AggregateId,
            accountNumber,
            auditLogs
        );
    }

    private async Task<BankAccountDto?> GetByEventReplayAsync(Guid accountId)
    {
        var streamId = StreamId.ForAggregate<BankAccount>(accountId);

        var stream = await _eventStore.GetStreamAsync(streamId);
        if (!stream.Exists)
        {
            return null;
        }

        var account = BankAccount.Rehydrate(stream.Events);

        return new BankAccountDto(
            account.Id,
            account.AccountNumber,
            account.OwnerName,
            account.Balance,
            account.IsActive,
            account.LastTransactionDate,
            account.Version
        );
    }

    private async Task<BankAccountDto?> GetByProjectionAsync(Guid accountId) =>
        await _projectionStore.GetAccountBalanceAsync(accountId);

    private async Task<BankAccountDto?> GetBySnapshotAsync(Guid accountId)
    {
        var streamId = StreamId.ForAggregate<BankAccount>(accountId);

        BankAccount? account = null;
        int fromVersion = -1;

        // Try to get latest snapshot
        var snapshotData = await _snapshotStore.GetLatestSnapshotAsync<BankAccountSnapshot>(accountId);
        if (snapshotData.HasValue)
        {
            var (snapshot, version) = snapshotData.Value;
            account = BankAccount.RestoreFromSnapshot(snapshot!);
            fromVersion = version;

            _logger.LogInformation("Restored account {AccountId} from snapshot at version {Version}",
                accountId, version);
        }

        // Get events after snapshot version from the stream
        var partialStream = await _eventStore.GetPartialStreamAsync(streamId, fromVersion);
        int eventsProcessed = partialStream.Events.Count;

        if (!partialStream.Exists && account is null)
        {
            _logger.LogDebug("No events or snapshots found in stream {StreamId}", streamId.Value);
            return null;
        }

        // If no snapshot was found, create empty aggregate
        if (account is null)
        {
            account = BankAccount.Rehydrate(partialStream.Events);
            _logger.LogInformation("No snapshot found for stream {StreamId}, processing all {EventCount} events",
                streamId.Value, eventsProcessed);
        }
        else
        {
            foreach (var @event in partialStream.Events)
            {
                account.ApplyEvent(@event);
            }
        }

        return new BankAccountDto(
            account.Id,
            account.AccountNumber,
            account.OwnerName,
            account.Balance,
            account.IsActive,
            account.LastTransactionDate,
            account.Version
        );
    }
}