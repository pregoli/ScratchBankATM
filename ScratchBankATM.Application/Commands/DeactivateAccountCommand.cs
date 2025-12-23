namespace ScratchBankATM.Application.Commands;

public record DeactivateAccountCommand : ScratchBankATMCommand
{
    public const string TopicName = "atm.account.deactivateaccountcommand";

    public Guid AccountId { get; init; }

    public DeactivateAccountCommand() : base(Guid.NewGuid())
    {
    }

    public DeactivateAccountCommand(Guid accountId) : base(Guid.NewGuid())
    {
        AccountId = accountId;
    }
}
