using ScratchBankATM.SharedKernel.IntegrationEvents;
using Microsoft.Extensions.Logging;
using Paramore.Brighter;
using Paramore.Brighter.Logging.Attributes;
using Paramore.Brighter.Policies.Attributes;

namespace ScratchBankATM.Application.Handlers;

public class AccountDeactivatedIntegrationEventHandler : RequestHandlerAsync<AccountDeactivatedIntegrationEvent>
{
    private readonly ILogger<AccountDeactivatedIntegrationEventHandler> _logger;

    public AccountDeactivatedIntegrationEventHandler(ILogger<AccountDeactivatedIntegrationEventHandler> logger)
    {
        _logger = logger;
    }

    [RequestLoggingAsync(step: 1, timing: HandlerTiming.Before)]
    [UsePolicyAsync(step: 2, policy: "RetryPolicy")]
    public override async Task<AccountDeactivatedIntegrationEvent> HandleAsync(
        AccountDeactivatedIntegrationEvent @event,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Processing account deactivated event: {AccountId}",
            @event.AccountId);

        return await base.HandleAsync(@event, cancellationToken);
    }
}
