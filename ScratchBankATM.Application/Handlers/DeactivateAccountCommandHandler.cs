using ScratchBankATM.Application.Commands;
using ScratchBankATM.Domain.Aggregate;
using ScratchBankATM.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Paramore.Brighter.Logging.Attributes;
using Paramore.Brighter.Policies.Attributes;
using Paramore.Brighter;
using ScratchBankATM.Domain.Repository;

namespace ScratchBankATM.Application.Handlers;

public class DeactivateAccountCommandHandler : RequestHandlerAsync<DeactivateAccountCommand>
{
    private readonly IAggregateRepository _aggregateRepository;
    private readonly ILogger<DeactivateAccountCommandHandler> _logger;

    public DeactivateAccountCommandHandler(
        IAggregateRepository aggregateRepository,
        ILogger<DeactivateAccountCommandHandler> logger)
    {
        _aggregateRepository = aggregateRepository;
        _logger = logger;
    }

    [RequestLoggingAsync(step: 1, timing: HandlerTiming.Before)]
    [UsePolicyAsync(step: 2, policy: "RetryPolicy")]
    public override async Task<DeactivateAccountCommand> HandleAsync(
        DeactivateAccountCommand command,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var account = await _aggregateRepository.GetByIdAsync<BankAccount>(command.AccountId);
            if (account is null)
            {
                throw new AccountNotFoundException(command.AccountId);
            }

            account.DeactivateAccount();

            await _aggregateRepository.SaveAsync(account);

            _logger.LogInformation("Account deactivated: {AccountId}", command.AccountId);

            return await base.HandleAsync(command, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deactivating account {AccountId}: {ErrorMessage}",
                command.AccountId, ex.Message);
            throw;
        }
    }
}