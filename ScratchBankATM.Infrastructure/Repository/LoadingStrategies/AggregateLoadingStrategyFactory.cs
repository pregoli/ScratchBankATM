using ScratchBankATM.Application.Interfaces;
using ScratchBankATM.Domain;
using ScratchBankATM.Domain.Aggregate;
using ScratchBankATM.Domain.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace ScratchBankATM.Infrastructure.Repository.LoadingStrategies;

public class AggregateLoadingStrategyFactory : IAggregateLoadingStrategyFactory
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ISnapshotPolicy _snapshotPolicy;

    public AggregateLoadingStrategyFactory(
        IServiceProvider serviceProvider,
        ISnapshotPolicy snapshotPolicy)
    {
        _serviceProvider = serviceProvider;
        _snapshotPolicy = snapshotPolicy;
    }

    public IAggregateLoadingStrategy<T> GetStrategy<T>() where T : AggregateRoot
    {
        // Use snapshot strategy if supported
        if (_snapshotPolicy.SupportsSnapshots<T>())
        {
            if (typeof(T) == typeof(BankAccount))
            {
                return (IAggregateLoadingStrategy<T>)_serviceProvider
                    .GetRequiredService<SnapshotLoadingStrategy>();
            }
        }

        // Fallback to event replay
        return _serviceProvider.GetRequiredService<EventReplayLoadingStrategy<T>>();
    }
}
