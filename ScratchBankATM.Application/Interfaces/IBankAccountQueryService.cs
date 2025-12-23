using ScratchBankATM.Application.Dtos;
using ScratchBankATM.Application.Queries;

namespace ScratchBankATM.Application.Interfaces;

public interface IBankAccountQueryService
{
    Task<BankAccountDto?> GetAccountBalanceAsync(
        GetBankAccountQuery query,
        QueryStrategy strategy = QueryStrategy.Projection);

    Task<IEnumerable<MonthlyCashFlowDto>> GetMonthlyCashFlowAsync(
        GetMonthlyCashFlowQuery query);

    Task<TransactionsListDto> GetTransactionsAsync(
        GetBankAccountTransactionsQuery query);

    Task<BankAccountAuditListDto> GetAuditAsync(
        GetBankAccountAuditQuery query);
}