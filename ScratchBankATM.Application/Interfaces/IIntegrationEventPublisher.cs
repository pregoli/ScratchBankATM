using ScratchBankATM.Domain.Events;

namespace ScratchBankATM.Application.Interfaces;

public interface IIntegrationEventPublisher
{
    /// <summary>
    /// Maps domain events to integration events and deposits them to outbox atomically
    /// This method is called within the same EF transaction as the domain event storage
    /// </summary>
    /// <param name="domainEvents">Domain events from the aggregate</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Task representing the async operation</returns>
    Task PublishFromDomainEventsAsync(
        IEnumerable<DomainEvent> domainEvents,
        CancellationToken cancellationToken = default);
}