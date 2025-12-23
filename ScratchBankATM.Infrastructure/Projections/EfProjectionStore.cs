using ScratchBankATM.Application.Dtos;
using ScratchBankATM.Application.Interfaces;
using ScratchBankATM.Infrastructure.EventStore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ScratchBankATM.Infrastructure.Projections;

public class EfProjectionStore : IProjectionStore
{
    private readonly EventStoreDbContext _dbContext;
    private readonly ILogger<EfProjectionStore> _logger;

    public EfProjectionStore(
        EventStoreDbContext dbContext,
        ILogger<EfProjectionStore> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<BankAccountDto?> GetAccountBalanceAsync(Guid accountId)
    {
        var projection = await _dbContext.BankAccountBalances
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.AccountId == accountId);

        if (projection is null)
        {
            _logger.LogWarning("Projection not found for account {AccountId}", accountId);
            return null;
        }

        return new BankAccountDto(
            projection.AccountId,
            projection.AccountNumber,
            projection.OwnerName,
            projection.Balance,
            projection.IsActive,
            projection.LastTransactionDate,
            projection.Version
        );
    }
    
    public async Task<IEnumerable<MonthlyCashFlowDto>> GetBankAccountMonthlyCashFlowsAsync(Guid accountId, int? year = null)
    {
        var cashFlowQuery = _dbContext.BankAccountMonthlyCashFlows
            .Where(cf => cf.AccountId == accountId);

        if (year.HasValue)
        {
            cashFlowQuery = cashFlowQuery.Where(cf => cf.Year == year);
        }

        var cashFlows = await cashFlowQuery
            .AsNoTracking()
            .OrderBy(cf => cf.Year)
            .ThenBy(cf => cf.Month)
            .Select(cf => new MonthlyCashFlowDto(
                cf.Year,
                cf.Month,
                cf.MoneyIn,
                cf.MoneyOut,
                cf.NetFlow,
                cf.TransactionCount
            ))
            .ToListAsync();

        return cashFlows;
    }
}