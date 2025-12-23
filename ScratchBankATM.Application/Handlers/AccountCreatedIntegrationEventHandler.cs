using ScratchBankATM.SharedKernel.IntegrationEvents;
using Microsoft.Extensions.Logging;
using Paramore.Brighter;
using Paramore.Brighter.Logging.Attributes;
using Paramore.Brighter.Policies.Attributes;

namespace ScratchBankATM.Application.Handlers;

public class AccountCreatedIntegrationEventHandler : RequestHandlerAsync<AccountCreatedIntegrationEvent>
{
    private readonly ILogger<AccountCreatedIntegrationEventHandler> _logger;

    public AccountCreatedIntegrationEventHandler(ILogger<AccountCreatedIntegrationEventHandler> logger)
    {
        _logger = logger;
    }

    [RequestLoggingAsync(step: 1, timing: HandlerTiming.Before)]
    [UsePolicyAsync(step: 2, policy: "RetryPolicy")]
    public override async Task<AccountCreatedIntegrationEvent> HandleAsync(AccountCreatedIntegrationEvent @event,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Processing account created event: {AccountId}, Owner: {OwnerName}, Initial Balance: {InitialBalance}",
            @event.AccountId,
            @event.OwnerName,
            @event.InitialBalance);

        return await base.HandleAsync(@event, cancellationToken);
    }
}