namespace ScratchBankATM.Api.Models;

public record TransactionRequest(
    decimal Amount,
    string Currency = "GBP"
);
