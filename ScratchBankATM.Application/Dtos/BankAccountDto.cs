using ScratchBankATM.Domain.ValueObjects;

namespace ScratchBankATM.Application.Dtos;

public record BankAccountDto(
    Guid Id,
    AccountNumber AccountNumber,
    string OwnerName,
    Money Balance,
    bool IsActive,
    DateTime LastTransactionDate,
    int Version
);
