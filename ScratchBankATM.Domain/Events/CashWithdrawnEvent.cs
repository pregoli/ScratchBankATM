namespace ScratchBankATM.Domain.Events;

public record CashWithdrawnEvent(
    Guid AccountId,
    decimal Amount,
    string Currency,
    decimal NewBalance) : DomainEvent;