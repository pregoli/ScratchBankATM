namespace ScratchBankATM.Domain.Events;

public record MoneyDepositedEvent(
    Guid AccountId,
    decimal Amount,
    string Currency,
    decimal NewBalance) : DomainEvent;
