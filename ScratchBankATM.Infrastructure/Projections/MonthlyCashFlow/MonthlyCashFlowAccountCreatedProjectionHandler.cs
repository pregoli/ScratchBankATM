using ScratchBankATM.Infrastructure.EventStore;
using ScratchBankATM.SharedKernel.IntegrationEvents;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Paramore.Brighter;
using Paramore.Brighter.Logging.Attributes;
using Paramore.Brighter.Policies.Attributes;

namespace ScratchBankATM.Infrastructure.Projections.MonthlyCashFlow;

public class MonthlyCashFlowAccountCreatedProjectionHandler : RequestHandlerAsync<AccountCreatedIntegrationEvent>
{
    private readonly EventStoreDbContext _dbContext;
    private readonly ILogger<MonthlyCashFlowAccountCreatedProjectionHandler> _logger;

    public MonthlyCashFlowAccountCreatedProjectionHandler(
        EventStoreDbContext dbContext,
        ILogger<MonthlyCashFlowAccountCreatedProjectionHandler> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    [RequestLoggingAsync(step: 1, timing: HandlerTiming.Before)]
    [UsePolicyAsync(step: 2, policy: "RetryPolicy")]
    public override async Task<AccountCreatedIntegrationEvent> HandleAsync(
        AccountCreatedIntegrationEvent @event,
        CancellationToken cancellationToken = default)
    {
        var year = @event.TimeStamp.Year;
        var month = @event.TimeStamp.Month;

        var projection = await _dbContext.BankAccountMonthlyCashFlows
            .FirstOrDefaultAsync(cf =>
                cf.AccountId == @event.AccountId &&
                cf.Year == year &&
                cf.Month == month,
                cancellationToken);

        if (projection is not null)
        {
            return await base.HandleAsync(@event, cancellationToken);
        }

        projection = BankAccountMonthlyCashFlowEntity.Create(@event.AccountId, year, month);
        
        _dbContext.BankAccountMonthlyCashFlows.Add(projection);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await base.HandleAsync(@event, cancellationToken);
    }
}