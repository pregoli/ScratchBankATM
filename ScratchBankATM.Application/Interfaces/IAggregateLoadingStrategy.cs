using ScratchBankATM.Domain;
using ScratchBankATM.Domain.ValueObjects;

namespace ScratchBankATM.Application.Interfaces;

public interface IAggregateLoadingStrategy<T> where T : AggregateRoot
{
    Task<T?> LoadAsync(StreamId streamId);
    bool SupportsType<TAggregate>() where TAggregate : AggregateRoot;
}
