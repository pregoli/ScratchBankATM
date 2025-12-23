using ScratchBankATM.Domain.ValueObjects;

namespace ScratchBankATM.Infrastructure.Projections.Balance;

public class BankAccountBalanceEntity : VersionedProjectionEntity
{
    private BankAccountBalanceEntity() { }

    public static BankAccountBalanceEntity Create(
        Guid id,
        AccountNumber accountNumber,
        string ownerName,
        Money initialBalance)
    {
        return new BankAccountBalanceEntity
        {
            AccountId = id,
            AccountNumber = accountNumber,
            OwnerName = ownerName,
            Balance = initialBalance,
            IsActive = true,
            LastTransactionDate = DateTime.UtcNow,
            Version = 0,
            LastUpdated = DateTime.UtcNow
        };
    }

    public Guid AccountId { get; private set; }
    public AccountNumber AccountNumber { get; private set; } = null!;
    public string OwnerName { get; private set; } = string.Empty;
    public Money Balance { get; private set; } = Money.Zero;
    public bool IsActive { get; private set; }
    public DateTime LastTransactionDate { get; private set; }
    public DateTime LastUpdated { get; private set; }

    public void DeactivateFromEvent(int eventVersion)
    {
        var validationResult = ValidateEventSequence(eventVersion);

        if (validationResult == EventProcessingResult.AlreadyProcessed)
            return;

        ValidateAndThrowIfInvalid(eventVersion, $"balance projection {AccountId}");

        Deactivate(eventVersion);
    }

    private void Deactivate(int version)
    {
        IsActive = false;
        Version = version;
        LastUpdated = DateTime.UtcNow;
    }

    public void UpdateBalanceFromEvent(decimal newBalance, int eventVersion)
    {
        var validationResult = ValidateEventSequence(eventVersion);

        if (validationResult == EventProcessingResult.AlreadyProcessed)
            return;

        ValidateAndThrowIfInvalid(eventVersion, $"balance projection {AccountId}");

        UpdateBalance(Money.Create(newBalance), eventVersion);
    }

    private void UpdateBalance(Money newBalance, int version)
    {
        Balance = newBalance;
        Version = version;
        LastTransactionDate = DateTime.UtcNow;
        LastUpdated = DateTime.UtcNow;
    }
}