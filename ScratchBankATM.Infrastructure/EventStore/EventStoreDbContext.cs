using ScratchBankATM.Infrastructure.EventStore.Configurations;
using ScratchBankATM.Infrastructure.EventStore.Entities;
using ScratchBankATM.Infrastructure.Projections.Balance;
using ScratchBankATM.Infrastructure.Projections.MonthlyCashFlow;
using Microsoft.EntityFrameworkCore;

namespace ScratchBankATM.Infrastructure.EventStore;

public class EventStoreDbContext : DbContext
{
    public DbSet<EventEntity> Events { get; set; } = null!;
    public DbSet<SnapshotEntity> Snapshots { get; set; } = null!;

    public DbSet<BankAccountBalanceEntity> BankAccountBalances { get; set; } = null!;
    public DbSet<BankAccountMonthlyCashFlowEntity> BankAccountMonthlyCashFlows { get; set; } = null!;

    public EventStoreDbContext(DbContextOptions<EventStoreDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new EventEntityConfiguration());
        modelBuilder.ApplyConfiguration(new BankAccountBalanceConfiguration());
        modelBuilder.ApplyConfiguration(new SnapshotEntityConfiguration());
        modelBuilder.ApplyConfiguration(new BankAccountMonthlyCashFlowConfiguration());
    }
}