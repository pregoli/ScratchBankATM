using ScratchBankATM.Domain;
using ScratchBankATM.Domain.Aggregate;
using ScratchBankATM.Domain.Repository;
using ScratchBankATM.Infrastructure.EventStore.Settings;
using Microsoft.Extensions.Options;

namespace ScratchBankATM.Infrastructure.EventStore;

public class ConfigurableSnapshotPolicy : ISnapshotPolicy
{
    private readonly SnapshotConfiguration _config;

    public ConfigurableSnapshotPolicy(IOptions<SnapshotConfiguration> config)
    {
        _config = config.Value;
    }

    public bool ShouldCreateSnapshot<T>(T aggregate) where T : AggregateRoot
    {
        if (!_config.Enabled)
            return false;

        if (!SupportsSnapshots<T>())
            return false;

        return aggregate.Version > 0 &&
           aggregate.Version % _config.SnapshotFrequency == 0;
    }

    public bool SupportsSnapshots<T>() where T : AggregateRoot
    {
        // Currently only BankAccount supports snapshots
        // This could be extended with an interface like ISnapshottable
        return typeof(T) == typeof(BankAccount);
    }
}