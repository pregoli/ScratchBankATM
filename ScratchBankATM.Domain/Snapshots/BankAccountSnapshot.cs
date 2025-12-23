using ScratchBankATM.Domain.Aggregate;

namespace ScratchBankATM.Domain.Snapshots;

public record BankAccountSnapshot
{
    public Guid Id { get; init; }
    public string AccountNumber { get; init; } = string.Empty;
    public string OwnerName { get; init; } = string.Empty;
    public decimal Balance { get; init; }
    public string Currency { get; init; } = "GBP";
    public bool IsActive { get; init; }
    public DateTime LastTransactionDate { get; init; }
    public int Version { get; init; }

    public static BankAccountSnapshot Create(BankAccount account)
    {
        return new BankAccountSnapshot
        {
            Id = account.Id,
            AccountNumber = account.AccountNumber.Value,
            OwnerName = account.OwnerName,
            Balance = account.Balance.Amount,
            Currency = account.Balance.Currency,
            IsActive = account.IsActive,
            LastTransactionDate = account.LastTransactionDate,
            Version = account.Version
        };
    }
}