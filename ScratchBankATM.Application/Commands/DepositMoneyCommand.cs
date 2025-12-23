namespace ScratchBankATM.Application.Commands;

public record DepositMoneyCommand : ScratchBankATMCommand
{
    public const string TopicName = "atm.account.depositmoneycommand";

    public Guid AccountId { get; init; }
    public decimal Amount { get; init; }
    public string Currency { get; init; } = "GBP";

    // Default constructor for serialization
    public DepositMoneyCommand() : base(Guid.NewGuid())
    {
    }

    // Main constructor with all required parameters
    public DepositMoneyCommand(
        Guid accountId,
        decimal amount,
        string currency = "GBP") : base(Guid.NewGuid())
    {
        AccountId = accountId;
        Amount = amount;
        Currency = currency;
    }
}
