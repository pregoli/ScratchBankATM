using ScratchBankATM.Application.Commands;
using ScratchBankATM.SharedKernel.IntegrationEvents;

namespace ScratchBankATM.Infrastructure.Messaging;

public static class SubscriptionTopics
{
    private static readonly Dictionary<Type, string> s_topics = new()
    {
        // Integration Events
        { typeof(AccountCreatedIntegrationEvent), "atm.account.created" },
        { typeof(AccountTransactionCompletedIntegrationEvent), "atm.account.transaction.completed" },
        { typeof(AccountDeactivatedIntegrationEvent), "atm.account.deactivated" },
        
        // Commands
        { typeof(CreateBankAccountCommand), "atm.bankaccount.create" },
        { typeof(DepositMoneyCommand), "atm.bankaccount.deposit" },
        { typeof(WithdrawCashCommand), "atm.bankaccount.withdraw" },
        { typeof(DeactivateAccountCommand), "atm.bankaccount.deactivate" }
    };

    public static string GetTopicName<T>(string environment)
    {
        if (!s_topics.TryGetValue(typeof(T), out var topic))
            throw new InvalidOperationException($"No topic mapping found for type {typeof(T).Name}");

        return $"{environment}.{topic}";
    }
}