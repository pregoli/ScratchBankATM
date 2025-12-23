namespace ScratchBankATM.Application.Dtos;

public record TransactionsListDto(
    Guid AccountId,
    string AccountNumber,
    List<TransactionDto> Transactions
);
