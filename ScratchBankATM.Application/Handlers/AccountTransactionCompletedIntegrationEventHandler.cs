using ScratchBankATM.SharedKernel.IntegrationEvents;
using Microsoft.Extensions.Logging;
using Paramore.Brighter;
using Paramore.Brighter.Logging.Attributes;
using Paramore.Brighter.Policies.Attributes;

namespace ScratchBankATM.Application.Handlers;

public class AccountTransactionCompletedIntegrationEventHandler : RequestHandlerAsync<AccountTransactionCompletedIntegrationEvent>
{
    private readonly ILogger<AccountTransactionCompletedIntegrationEventHandler> _logger;

    public AccountTransactionCompletedIntegrationEventHandler(ILogger<AccountTransactionCompletedIntegrationEventHandler> logger)
    {
        _logger = logger;
    }

    [RequestLoggingAsync(step: 1, timing: HandlerTiming.Before)]
    [UsePolicyAsync(step: 2, policy: "RetryPolicy")]
    public override async Task<AccountTransactionCompletedIntegrationEvent> HandleAsync(AccountTransactionCompletedIntegrationEvent @event,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Processing account transaction: {AccountId}, Type: {TransactionType}, Amount: {Amount}, New Balance: {NewBalance}",
            @event.AccountId,
            @event.TransactionType,
            @event.Amount,
            @event.NewBalance);

        return await base.HandleAsync(@event, cancellationToken);
    }
}
