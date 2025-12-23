using ScratchBankATM.Application.Commands;
using ScratchBankATM.Domain.Aggregate;
using ScratchBankATM.Domain.Exceptions;
using ScratchBankATM.Domain.ValueObjects;
using Microsoft.Extensions.Logging;
using Paramore.Brighter.Logging.Attributes;
using Paramore.Brighter.Policies.Attributes;
using Paramore.Brighter;
using ScratchBankATM.Domain.Repository;

namespace ScratchBankATM.Application.Handlers;

public class WithdrawCashCommandHandler : RequestHandlerAsync<WithdrawCashCommand>
{
    private readonly IAggregateRepository _aggregateRepository;
    private readonly ILogger<WithdrawCashCommandHandler> _logger;

    public WithdrawCashCommandHandler(
        IAggregateRepository aggregateRepository,
        ILogger<WithdrawCashCommandHandler> logger)
    {
        _aggregateRepository = aggregateRepository;
        _logger = logger;
    }

    [RequestLoggingAsync(step: 1, timing: HandlerTiming.Before)]
    [UsePolicyAsync(step: 2, policy: "ConcurrencyRetryPolicy")]
    public override async Task<WithdrawCashCommand> HandleAsync(
        WithdrawCashCommand command,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var account = await _aggregateRepository.GetByIdAsync<BankAccount>(command.AccountId);
            if (account is null)
            {
                throw new AccountNotFoundException(command.AccountId);
            }

            var amount = Money.Create(command.Amount, command.Currency);
            account.WithdrawCash(amount);

            await _aggregateRepository.SaveAsync(account);

            _logger.LogInformation("Cash withdrawn: {Amount} {Currency} from account {AccountId}",
                command.Amount, command.Currency, command.AccountId);

            return await base.HandleAsync(command, cancellationToken);
        }
        catch (ConcurrencyException ex)
        {
            _logger.LogWarning(ex!.Message, command.AccountId);
            throw;
        }
        catch (InsufficientFundsException ex)
        {
            _logger.LogWarning(ex, ex.Message, command.AccountId);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error withdrawing cash from account {AccountId}: {ErrorMessage}",
                command.AccountId, ex.Message);
            throw;
        }
    }
}