using ScratchBankATM.Application.Dtos;

namespace ScratchBankATM.Application.Interfaces;

public interface IProjectionStore
{
    Task<BankAccountDto?> GetAccountBalanceAsync(Guid accountId);

    Task<IEnumerable<MonthlyCashFlowDto>> GetBankAccountMonthlyCashFlowsAsync(Guid accountId, int? year = null);
}