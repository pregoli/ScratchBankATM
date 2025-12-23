using ScratchBankATM.Infrastructure.Projections.MonthlyCashFlow;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class BankAccountMonthlyCashFlowConfiguration : IEntityTypeConfiguration<BankAccountMonthlyCashFlowEntity>
{
    public void Configure(EntityTypeBuilder<BankAccountMonthlyCashFlowEntity> builder)
    {
        builder.ToTable("MonthlyCashFlow", "BankAccounts");

        builder.HasKey(e => new { e.AccountId, e.Year, e.Month });

        builder.OwnsOne(e => e.MoneyIn, moneyIn =>
        {
            moneyIn.Property(m => m.Amount)
                .HasColumnName("MoneyIn")
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            moneyIn.Property(m => m.Currency)
                .HasColumnName("MoneyInCurrency")
                .HasMaxLength(10)
                .HasDefaultValue("GBP")
                .IsRequired();
        });

        builder.OwnsOne(e => e.MoneyOut, moneyOut =>
        {
            moneyOut.Property(m => m.Amount)
                .HasColumnName("MoneyOut")
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            moneyOut.Property(m => m.Currency)
                .HasColumnName("MoneyOutCurrency")
                .HasMaxLength(10)
                .HasDefaultValue("GBP")
                .IsRequired();
        });

        builder.Property(e => e.TransactionCount)
            .IsRequired();

        builder.Property(e => e.LastUpdated)
            .IsRequired();

        builder.HasIndex(e => e.AccountId)
            .HasDatabaseName("IX_BankAccounts_MonthlyCashFlow_AccountId");

        builder.HasIndex(e => new { e.Year, e.Month })
            .HasDatabaseName("IX_BankAccounts_MonthlyCashFlow_Period");
    }
}