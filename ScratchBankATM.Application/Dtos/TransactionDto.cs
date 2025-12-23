namespace ScratchBankATM.Application.Dtos;

public record TransactionDto(
    Guid Id,
    DateTime Timestamp,
    string Type,
    decimal Amount,
    decimal BalanceAfter,
    int Version
);
