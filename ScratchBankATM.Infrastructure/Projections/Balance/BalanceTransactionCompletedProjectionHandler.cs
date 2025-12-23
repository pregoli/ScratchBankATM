using ScratchBankATM.Domain.Exceptions;
using ScratchBankATM.Domain.ValueObjects;
using ScratchBankATM.Infrastructure.EventStore;
using ScratchBankATM.SharedKernel.IntegrationEvents;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Paramore.Brighter;
using Paramore.Brighter.Logging.Attributes;
using Paramore.Brighter.Policies.Attributes;

namespace ScratchBankATM.Infrastructure.Projections.Balance;

public class BalanceTransactionCompletedProjectionHandler : RequestHandlerAsync<AccountTransactionCompletedIntegrationEvent>
{
    private readonly EventStoreDbContext _dbContext;
    private readonly ILogger<BalanceTransactionCompletedProjectionHandler> _logger;

    public BalanceTransactionCompletedProjectionHandler(
        EventStoreDbContext dbContext,
        ILogger<BalanceTransactionCompletedProjectionHandler> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    [RequestLoggingAsync(step: 1, timing: HandlerTiming.Before)]
    [UsePolicyAsync(step: 2, policy: "RetryPolicy")]
    public override async Task<AccountTransactionCompletedIntegrationEvent> HandleAsync(
        AccountTransactionCompletedIntegrationEvent @event,
        CancellationToken cancellationToken = default)
    {
        var projection = await _dbContext.BankAccountBalances
            .FirstOrDefaultAsync(p => p.AccountId == @event.AccountId, cancellationToken);

        try
        {
            projection!.UpdateBalanceFromEvent(@event.NewBalance, @event.Version);

            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (EventSequenceGapException ex)
        {
            _logger.LogError(ex, "Sequence gap detected for account {AccountId}", @event.AccountId);
            throw;
        }
        catch (EventOutOfOrderException ex)
        {
            _logger.LogError(ex, "Out of order event for account {AccountId}", @event.AccountId);
            throw;
        }

        return await base.HandleAsync(@event, cancellationToken);
    }
}