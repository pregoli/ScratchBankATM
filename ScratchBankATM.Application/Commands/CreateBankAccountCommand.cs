namespace ScratchBankATM.Application.Commands;

public record CreateBankAccountCommand : ScratchBankATMCommand
{
    public const string TopicName = "atm.account.createbankaccountCommand";

    public string AccountNumber { get; init; }
    public string OwnerName { get; init; }
    public decimal InitialBalance { get; init; }

    public CreateBankAccountCommand() : base(Guid.NewGuid())
    {
    }

    public CreateBankAccountCommand(
        string accountNumber,
        string ownerName,
        decimal initialBalance = 0) : base(Guid.NewGuid())
    {
        AccountNumber = accountNumber;
        OwnerName = ownerName;
        InitialBalance = initialBalance;
    }
}
