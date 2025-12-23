namespace ScratchBankATM.Application.Dtos;

public record BankAccountAuditDto(
    Guid Id,
    DateTime Timestamp,
    string Type,
    int Version
);
