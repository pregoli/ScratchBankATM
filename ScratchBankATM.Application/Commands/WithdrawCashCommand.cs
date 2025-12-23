namespace ScratchBankATM.Application.Commands;

public record WithdrawCashCommand : ScratchBankATMCommand
{
    public const string TopicName = "atm.account.withdrawcashcommand";

    public Guid AccountId { get; init; }
    public decimal Amount { get; init; }
    public string Currency { get; init; } = "GBP";

    public WithdrawCashCommand() : base(Guid.NewGuid())
    {
    }

    public WithdrawCashCommand(
        Guid accountId,
        decimal amount,
        string currency = "GBP") : base(Guid.NewGuid())
    {
        AccountId = accountId;
        Amount = amount;
        Currency = currency;
    }
}
