namespace ScratchBankATM.SharedKernel.IntegrationEvents;

public record AccountCreatedIntegrationEvent : ScratchBankATMEvent
{
    public const string TopicName = "atm.account.created";

    public Guid AccountId { get; set; }

    public string AccountNumber { get; set; }
    public string OwnerName { get; set; }
    public decimal InitialBalance { get; set; }

    public AccountCreatedIntegrationEvent() : base(Guid.NewGuid())
    {
    }

    public AccountCreatedIntegrationEvent(Guid id) : base(id)
    {
    }

    public AccountCreatedIntegrationEvent(
        Guid accountId,
        string accountNumber,
        string ownerName,
        decimal initialBalance) : base(accountId)
    {
        AccountId = accountId;
        AccountNumber = accountNumber;
        OwnerName = ownerName;
        InitialBalance = initialBalance;
    }
}
