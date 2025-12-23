using ScratchBankATM.Domain.Exceptions;
using ScratchBankATM.Infrastructure.EventStore;
using ScratchBankATM.SharedKernel.IntegrationEvents;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Paramore.Brighter;
using Paramore.Brighter.Logging.Attributes;
using Paramore.Brighter.Policies.Attributes;

namespace ScratchBankATM.Infrastructure.Projections.MonthlyCashFlow;

public class MonthlyCashFlowTransactionCompletedProjectionHandler : RequestHandlerAsync<AccountTransactionCompletedIntegrationEvent>
{
    private readonly EventStoreDbContext _dbContext;
    private readonly ILogger<MonthlyCashFlowTransactionCompletedProjectionHandler> _logger;

    public MonthlyCashFlowTransactionCompletedProjectionHandler(
        EventStoreDbContext dbContext,
        ILogger<MonthlyCashFlowTransactionCompletedProjectionHandler> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    [RequestLoggingAsync(step: 1, timing: HandlerTiming.Before)]
    [UsePolicyAsync(step: 2, policy: "RetryPolicy")]
    public override async Task<AccountTransactionCompletedIntegrationEvent> HandleAsync(
        AccountTransactionCompletedIntegrationEvent @event,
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

        try
        {
            projection!.RecordTransaction(@event.TransactionType, @event.Amount, @event.Version);

            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Updated monthly cash flow for Account {AccountId}, {Year}-{Month:D2}: {TransactionType} {Amount} at version {Version}",
                @event.AccountId, year, month, @event.TransactionType, @event.Amount, @event.Version);
        }
        catch (EventSequenceGapException ex)
        {
            _logger.LogError(ex, "Sequence gap detected for monthly cash flow Account {AccountId}, {Year}-{Month:D2}",
                @event.AccountId, year, month);
            throw;
        }
        catch (EventOutOfOrderException ex)
        {
            _logger.LogError(ex, "Out of order event for monthly cash flow Account {AccountId}, {Year}-{Month:D2}",
                @event.AccountId, year, month);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing monthly cash flow for Account {AccountId}, {Year}-{Month:D2}: {ErrorMessage}",
                @event.AccountId, year, month, ex.Message);
            throw;
        }

        return await base.HandleAsync(@event, cancellationToken);
    }
}