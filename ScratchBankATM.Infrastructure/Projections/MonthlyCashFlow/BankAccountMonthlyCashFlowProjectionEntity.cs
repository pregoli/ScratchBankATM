using ScratchBankATM.Domain.ValueObjects;

namespace ScratchBankATM.Infrastructure.Projections.MonthlyCashFlow;

public class BankAccountMonthlyCashFlowEntity : VersionedProjectionEntity
{
    private BankAccountMonthlyCashFlowEntity() { }

    public static BankAccountMonthlyCashFlowEntity Create(
        Guid accountId,
        int year,
        int month)
    {
        return new BankAccountMonthlyCashFlowEntity
        {
            AccountId = accountId,
            Year = year,
            Month = month,
            MoneyIn = Money.Zero,
            MoneyOut = Money.Zero,
            TransactionCount = 0,
            Version = 0,
            LastUpdated = DateTime.UtcNow
        };
    }

    public Guid AccountId { get; private set; }
    public int Year { get; private set; }
    public int Month { get; private set; }
    public Money MoneyIn { get; private set; } = Money.Zero;
    public Money MoneyOut { get; private set; } = Money.Zero;
    public Money NetFlow => Money.Create(MoneyIn.Amount - MoneyOut.Amount, MoneyIn.Currency);
    public int TransactionCount { get; private set; }
    public DateTime LastUpdated { get; private set; }

    public void RecordTransaction(string transactionType, decimal amount, int eventVersion)
    {
        var validationResult = ValidateEventSequence(eventVersion);

        if (validationResult == EventProcessingResult.AlreadyProcessed)
            return;

        ValidateAndThrowIfInvalid(eventVersion, $"monthly cash flow {AccountId} {Year}-{Month:D2}");

        ApplyTransaction(transactionType, amount, eventVersion);
    }

    private void ApplyTransaction(string transactionType, decimal amount, int eventVersion)
    {
        switch (transactionType)
        {
            case "Deposit":
                RecordDeposit(amount, eventVersion);
                break;
            case "Withdrawal":
                RecordWithdrawal(amount, eventVersion);
                break;
            default:
                throw new InvalidOperationException($"Unknown transaction type: {transactionType}");
        }
    }

    private void RecordDeposit(decimal amount, int version)
    {
        MoneyIn = Money.Create(MoneyIn.Amount + amount, MoneyIn.Currency);
        TransactionCount++;
        Version = version;
        LastUpdated = DateTime.UtcNow;
    }

    private void RecordWithdrawal(decimal amount, int version)
    {
        MoneyOut = Money.Create(MoneyOut.Amount + amount, MoneyOut.Currency);
        TransactionCount++;
        Version = version;
        LastUpdated = DateTime.UtcNow;
    }
}