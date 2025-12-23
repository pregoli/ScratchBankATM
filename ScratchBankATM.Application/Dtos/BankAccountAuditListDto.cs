using ScratchBankATM.Application.Dtos;

public record BankAccountAuditListDto(
    Guid AccountId,
    string AccountNumber,
    List<BankAccountAuditDto> AuditLogs
);

