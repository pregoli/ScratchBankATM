namespace ScratchBankATM.Domain.Events;

public record BankAccountDeactivatedEvent(Guid AccountId) : DomainEvent;
