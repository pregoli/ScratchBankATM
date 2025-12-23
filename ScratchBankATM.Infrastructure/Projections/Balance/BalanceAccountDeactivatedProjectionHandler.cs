using ScratchBankATM.Domain.Exceptions;
using ScratchBankATM.Infrastructure.EventStore;
using ScratchBankATM.SharedKernel.IntegrationEvents;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Paramore.Brighter;
using Paramore.Brighter.Logging.Attributes;
using Paramore.Brighter.Policies.Attributes;

namespace ScratchBankATM.Infrastructure.Projections.Balance;

public class BalanceAccountDeactivatedProjectionHandler : RequestHandlerAsync<AccountDeactivatedIntegrationEvent>
{
    private readonly EventStoreDbContext _dbContext;
    private readonly ILogger<BalanceAccountDeactivatedProjectionHandler> _logger;

    public BalanceAccountDeactivatedProjectionHandler(
        EventStoreDbContext dbContext,
        ILogger<BalanceAccountDeactivatedProjectionHandler> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    [RequestLoggingAsync(step: 1, timing: HandlerTiming.Before)]
    [UsePolicyAsync(step: 2, policy: "RetryPolicy")]
    public override async Task<AccountDeactivatedIntegrationEvent> HandleAsync(
        AccountDeactivatedIntegrationEvent @event,
        CancellationToken cancellationToken = default)
    {
        var projection = await _dbContext.BankAccountBalances
            .FirstOrDefaultAsync(p => p.AccountId == @event.AccountId, cancellationToken);

        if (projection is null)
        {
            return await base.HandleAsync(@event, cancellationToken);
        }

        try
        {
            projection.DeactivateFromEvent(@event.Version);

            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (EventSequenceGapException ex)
        {
            _logger.LogError(ex, "Sequence gap detected for balance deactivation Account {AccountId}", @event.AccountId);
            throw;
        }
        catch (EventOutOfOrderException ex)
        {
            _logger.LogError(ex, "Out of order event for balance deactivation Account {AccountId}", @event.AccountId);
            throw;
        }

        return await base.HandleAsync(@event, cancellationToken);
    }
}