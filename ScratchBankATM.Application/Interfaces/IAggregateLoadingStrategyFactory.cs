using ScratchBankATM.Domain;

namespace ScratchBankATM.Application.Interfaces;

public interface IAggregateLoadingStrategyFactory
{
    IAggregateLoadingStrategy<T> GetStrategy<T>() where T : AggregateRoot;
}
