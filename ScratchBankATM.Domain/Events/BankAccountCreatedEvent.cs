namespace ScratchBankATM.Domain.Events;

public record BankAccountCreatedEvent(
    Guid AccountId,
    string AccountNumber,
    string OwnerName,
    decimal InitialBalance) : DomainEvent;
