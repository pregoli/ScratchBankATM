using ScratchBankATM.Domain.ValueObjects;

namespace ScratchBankATM.Application.Dtos;

public record MonthlyCashFlowDto(
    int Year,
    int Month,
    Money MoneyIn,
    Money MoneyOut,
    Money NetFlow,
    int TransactionCount
);