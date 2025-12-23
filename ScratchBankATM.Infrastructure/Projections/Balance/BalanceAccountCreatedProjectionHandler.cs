using ScratchBankATM.Domain.ValueObjects;
using ScratchBankATM.Infrastructure.EventStore;
using ScratchBankATM.SharedKernel.IntegrationEvents;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Paramore.Brighter;
using Paramore.Brighter.Logging.Attributes;
using Paramore.Brighter.Policies.Attributes;

namespace ScratchBankATM.Infrastructure.Projections.Balance;

public class BalanceAccountCreatedProjectionHandler : RequestHandlerAsync<AccountCreatedIntegrationEvent>
{
    private readonly EventStoreDbContext _dbContext;
    private readonly ILogger<BalanceAccountCreatedProjectionHandler> _logger;

    public BalanceAccountCreatedProjectionHandler(
        EventStoreDbContext dbContext,
        ILogger<BalanceAccountCreatedProjectionHandler> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    [RequestLoggingAsync(step: 1, timing: HandlerTiming.Before)]
    [UsePolicyAsync(step: 2, policy: "RetryPolicy")]
    public override async Task<AccountCreatedIntegrationEvent> HandleAsync(
        AccountCreatedIntegrationEvent @event,
        CancellationToken cancellationToken = default)
    {
        var projection = await _dbContext.BankAccountBalances
            .FirstOrDefaultAsync(p => p.AccountId == @event.AccountId, cancellationToken);

        if (projection is not null)
        {
            return await base.HandleAsync(@event, cancellationToken);
        }

        var accountNumber = AccountNumber.Create(@event.AccountNumber);
        var initialBalance = Money.Create(@event.InitialBalance);

        projection = BankAccountBalanceEntity.Create(
            @event.AccountId,
            accountNumber,
            @event.OwnerName,
            initialBalance);

        _dbContext.BankAccountBalances.Add(projection);

        await _dbContext.SaveChangesAsync(cancellationToken);
        return await base.HandleAsync(@event, cancellationToken);
    }
}