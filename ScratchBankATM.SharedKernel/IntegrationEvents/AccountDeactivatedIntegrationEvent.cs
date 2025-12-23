namespace ScratchBankATM.SharedKernel.IntegrationEvents;

public record AccountDeactivatedIntegrationEvent : ScratchBankATMEvent
{
    public const string TopicName = "atm.account.deactivated";

    public Guid AccountId { get; set; }

    public AccountDeactivatedIntegrationEvent() : base(Guid.NewGuid())
    {
    }

    public AccountDeactivatedIntegrationEvent(Guid id) : base(id)
    {
    }

    public AccountDeactivatedIntegrationEvent(Guid accountId, bool _) : base(Guid.NewGuid())
    {
        AccountId = accountId;
    }
}