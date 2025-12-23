namespace ScratchBankATM.Api.Models;

public record CreateAccountRequest(
    string AccountNumber,
    string OwnerName,
    decimal InitialBalance
);
