using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ScratchBankATM.Infrastructure.Projections.Balance;

public class BankAccountBalanceConfiguration : IEntityTypeConfiguration<BankAccountBalanceEntity>
{
    public void Configure(EntityTypeBuilder<BankAccountBalanceEntity> builder)
    {
        builder.ToTable("Balance", "BankAccounts");

        builder.HasKey(e => e.AccountId);

        builder.OwnsOne(e => e.AccountNumber, accountNumber =>
        {
            accountNumber.Property(an => an.Value)
                .HasColumnName("AccountNumber")
                .HasMaxLength(100)
                .IsRequired();

            accountNumber.HasIndex(an => an.Value)
                .HasDatabaseName("IX_BankAccounts_Balance_AccountNumber");
        });

        builder.Property(e => e.OwnerName)
            .HasMaxLength(255)
            .IsRequired();

        builder.OwnsOne(e => e.Balance, balance =>
        {
            balance.Property(m => m.Amount)
                .HasColumnName("Balance")
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            balance.Property(m => m.Currency)
                .HasColumnName("Currency")
                .HasMaxLength(10)
                .HasDefaultValue("GBP")
                .IsRequired();
        });

        builder.Property(e => e.IsActive)
            .IsRequired();

        builder.Property(e => e.LastTransactionDate)
            .IsRequired();

        builder.Property(e => e.Version)
            .IsRequired();

        builder.Property(e => e.LastUpdated)
            .IsRequired();
    }
}