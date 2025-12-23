namespace ScratchBankATM.Application.Queries;

public record GetMonthlyCashFlowQuery(
    Guid AccountId,
    int? Year = null
);