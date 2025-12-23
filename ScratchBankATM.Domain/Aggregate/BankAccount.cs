using ScratchBankATM.Domain.Events;
using ScratchBankATM.Domain.Exceptions;
using ScratchBankATM.Domain.Snapshots;
using ScratchBankATM.Domain.ValueObjects;

namespace ScratchBankATM.Domain.Aggregate;

public class BankAccount : AggregateRoot
{
    public AccountNumber AccountNumber { get; private set; }
    public string OwnerName { get; private set; }
    public Money Balance { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime LastTransactionDate { get; private set; }

    private BankAccount()
    {
        Balance = Money.Zero;
        IsActive = true;
        OwnerName = string.Empty;
    }

    public static BankAccount Create(Guid id, AccountNumber accountNumber, string ownerName, decimal initialBalance = 0)
    {
        var account = new BankAccount
        {
            Id = id
        };

        account.AddEvent(new BankAccountCreatedEvent(
            id,
            accountNumber.Value,
            ownerName,
            initialBalance));

        return account;
    }

    public static BankAccount Rehydrate(IEnumerable<DomainEvent> events)
    {
        return ReplayEvents<BankAccount>(events);
    }

    public BankAccountSnapshot CreateSnapshot()
    {
        return BankAccountSnapshot.Create(this);
    }

    public static BankAccount RestoreFromSnapshot(BankAccountSnapshot snapshot)
    {
        var account = new BankAccount
        {
            Id = snapshot.Id,
            AccountNumber = AccountNumber.Create(snapshot.AccountNumber),
            OwnerName = snapshot.OwnerName,
            Balance = Money.Create(snapshot.Balance, snapshot.Currency),
            IsActive = snapshot.IsActive,
            LastTransactionDate = snapshot.LastTransactionDate,
            Version = snapshot.Version
        };

        return account;
    }

    public void DepositMoney(Money amount)
    {
        EnsureActiveAccount();

        if (amount.Amount <= 0)
        {
            throw new DepositAmountMustBePositiveException(amount.Amount);
        }

        AddEvent(new MoneyDepositedEvent(
            Id,
            amount.Amount,
            amount.Currency,
            Balance.Amount + amount.Amount));
    }

    public void WithdrawCash(Money amount)
    {
        EnsureActiveAccount();

        if (amount.Amount <= 0)
        {
            throw new WithdrawalAmountMustBePositiveException(amount.Amount);
        }

        if (Balance.Amount < amount.Amount)
        {
            throw new InsufficientFundsException(Id, amount.Amount, Balance.Amount);
        }

        AddEvent(new CashWithdrawnEvent(
            Id,
            amount.Amount,
            amount.Currency,
            Balance.Amount - amount.Amount));
    }

    public void DeactivateAccount()
    {
        if (!IsActive)
        {
            return;
        }

        AddEvent(new BankAccountDeactivatedEvent(Id));
    }

    private void EnsureActiveAccount()
    {
        if (!IsActive)
        {
            throw new AccountNotActiveException(Id);
        }
    }

    protected internal void Apply(BankAccountCreatedEvent @event)
    {
        Id = @event.AccountId;
        AccountNumber = AccountNumber.Create(@event.AccountNumber);
        OwnerName = @event.OwnerName;
        Balance = Money.Create(@event.InitialBalance);
        IsActive = true;
        LastTransactionDate = @event.Timestamp;
    }

    protected internal void Apply(MoneyDepositedEvent @event)
    {
        Balance = Money.Create(@event.NewBalance, @event.Currency);
        LastTransactionDate = @event.Timestamp;
    }

    protected internal void Apply(CashWithdrawnEvent @event)
    {
        Balance = Money.Create(@event.NewBalance, @event.Currency);
        LastTransactionDate = @event.Timestamp;
    }

    protected internal void Apply(BankAccountDeactivatedEvent @event)
    {
        IsActive = false;
    }
}