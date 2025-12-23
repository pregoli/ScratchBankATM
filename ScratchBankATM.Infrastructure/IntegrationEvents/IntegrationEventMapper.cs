using ScratchBankATM.Domain.Events;
using ScratchBankATM.SharedKernel.IntegrationEvents;

namespace ScratchBankATM.Infrastructure.IntegrationEvents;

public static class IntegrationEventMapper
{
    public static IEnumerable<ScratchBankATMEvent> MapToIntegrationEvents(IEnumerable<DomainEvent> domainEvents)
    {
        foreach (var domainEvent in domainEvents)
        {
            ScratchBankATMEvent? integrationEvent = null;

            switch (domainEvent)
            {
                case BankAccountCreatedEvent created:
                    integrationEvent = new AccountCreatedIntegrationEvent(
                        created.AccountId,
                        created.AccountNumber,
                        created.OwnerName,
                        created.InitialBalance);
                    break;

                case MoneyDepositedEvent deposited:
                    integrationEvent = new AccountTransactionCompletedIntegrationEvent(
                        deposited.AccountId,
                        "Deposit",
                        deposited.Amount,
                        deposited.NewBalance);
                    break;

                case CashWithdrawnEvent withdrawn:
                    integrationEvent = new AccountTransactionCompletedIntegrationEvent(
                        withdrawn.AccountId,
                        "Withdrawal",
                        withdrawn.Amount,
                        withdrawn.NewBalance);
                    break;

                case BankAccountDeactivatedEvent deactivated:
                    integrationEvent = new AccountDeactivatedIntegrationEvent(
                        deactivated.AccountId,
                        true);
                    break;
            }

            if (integrationEvent != null)
            {
                integrationEvent.Version = domainEvent.Version;
                yield return integrationEvent;
            }
        }
    }
}