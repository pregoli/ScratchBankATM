using ScratchBankATM.Application.Commands;
using ScratchBankATM.Domain.Aggregate;
using ScratchBankATM.Domain.Exceptions;
using ScratchBankATM.Domain.Repository;
using ScratchBankATM.Domain.ValueObjects;
using Microsoft.Extensions.Logging;
using Paramore.Brighter;
using Paramore.Brighter.Logging.Attributes;
using Paramore.Brighter.Policies.Attributes;

namespace ScratchBankATM.Application.Handlers;

public class CreateBankAccountCommandHandler : RequestHandlerAsync<CreateBankAccountCommand>
{
    private readonly IAggregateRepository _aggregateRepository;
    private readonly ILogger<CreateBankAccountCommandHandler> _logger;

    public CreateBankAccountCommandHandler(
        IAggregateRepository aggregateRepository,
        ILogger<CreateBankAccountCommandHandler> logger)
    {
        _aggregateRepository = aggregateRepository;
        _logger = logger;
    }

    [RequestLoggingAsync(step: 1, timing: HandlerTiming.Before)]
    [UsePolicyAsync(step: 2, policy: "ConcurrencyRetryPolicy")]
    public override async Task<CreateBankAccountCommand> HandleAsync(
        CreateBankAccountCommand command,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var existingAccount = await _aggregateRepository.GetByIdAsync<BankAccount>(command.Id);
            if (existingAccount is not null)
            {
                _logger.LogInformation("Account {AccountId} already exists, skipping creation", command.Id);
                return await base.HandleAsync(command, cancellationToken);
            }

            var account = BankAccount.Create(
                command.Id,
                AccountNumber.Create(command.AccountNumber),
                command.OwnerName,
                command.InitialBalance);

            await _aggregateRepository.SaveAsync(account);

            _logger.LogInformation("Bank account created: {AccountId}, Owner: {OwnerName}", account.Id, command.OwnerName);

            return await base.HandleAsync(command, cancellationToken);
        }
        catch (ConcurrencyException ex)
        {
            _logger.LogWarning(ex.Message, command.Id);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating bank account");
            throw;
        }
    }
}