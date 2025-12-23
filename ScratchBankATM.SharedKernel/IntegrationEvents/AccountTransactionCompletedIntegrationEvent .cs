namespace ScratchBankATM.SharedKernel.IntegrationEvents;

public record AccountTransactionCompletedIntegrationEvent : ScratchBankATMEvent
{
    public const string TopicName = "atm.account.transaction.completed";

    public Guid AccountId { get; set; }
    public string TransactionType { get; set; }
    public decimal Amount { get; set; }
    public decimal NewBalance { get; set; }

    public AccountTransactionCompletedIntegrationEvent() : base(Guid.NewGuid())
    {
    }

    public AccountTransactionCompletedIntegrationEvent(Guid id) : base(id)
    {
    }

    public AccountTransactionCompletedIntegrationEvent(
        Guid accountId,
        string transactionType,
        decimal amount,
        decimal newBalance) : base(Guid.NewGuid())
    {
        AccountId = accountId;
        TransactionType = transactionType;
        Amount = amount;
        NewBalance = newBalance;
    }
}
