using ScratchBankATM.Application.Interfaces;
using ScratchBankATM.Domain.Events;
using ScratchBankATM.Infrastructure.IntegrationEvents;
using ScratchBankATM.SharedKernel.IntegrationEvents;
using Microsoft.Extensions.Logging;
using Paramore.Brighter;

namespace ScratchBankATM.Infrastructure.Messaging.Implementations;

public class IntegrationEventPublisher : IIntegrationEventPublisher
{
    private readonly IAmACommandProcessor _commandProcessor;
    private readonly ILogger<IntegrationEventPublisher> _logger;

    public IntegrationEventPublisher(
        IAmACommandProcessor commandProcessor,
        ILogger<IntegrationEventPublisher> logger)
    {
        _commandProcessor = commandProcessor;
        _logger = logger;
    }

    public async Task PublishFromDomainEventsAsync(
        IEnumerable<DomainEvent> domainEvents,
        CancellationToken cancellationToken = default)
    {
        var integrationEvents = IntegrationEventMapper.MapToIntegrationEvents(domainEvents).ToList();
        foreach (var integrationEvent in integrationEvents)
        {
            try
            {
                switch (integrationEvent)
                {
                    case AccountCreatedIntegrationEvent createdEvent:
                        await _commandProcessor.DepositPostAsync(createdEvent, cancellationToken: cancellationToken);
                        break;

                    case AccountTransactionCompletedIntegrationEvent transactionEvent:
                        await _commandProcessor.DepositPostAsync(transactionEvent, cancellationToken: cancellationToken);
                        break;

                    case AccountDeactivatedIntegrationEvent deactivatedEvent:
                        await _commandProcessor.DepositPostAsync(deactivatedEvent, cancellationToken: cancellationToken);
                        break;

                    default:
                        var eventType = integrationEvent.GetType().Name;
                        throw new InvalidOperationException($"Unknown integration event type: {eventType}. " +
                            "Either add handling for this event type or remove it from the IntegrationEventMapper.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error depositing integration event to outbox: {ErrorMessage}", ex.Message);
                throw;
            }
        }
    }
}