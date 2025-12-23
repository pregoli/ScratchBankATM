namespace ScratchBankATM.Domain.Repository;

public interface IAggregateRepository
{
    /// <summary>
    /// Load an aggregate by its identifier, using snapshots when available
    /// </summary>
    /// <typeparam name="T">Aggregate type</typeparam>
    /// <param name="aggregateId">Aggregate identifier</param>
    /// <returns>The aggregate instance or null if not found</returns>
    Task<T?> GetByIdAsync<T>(Guid aggregateId) where T : AggregateRoot;

    /// <summary>
    /// Save an aggregate, handling events, snapshots, and integration events
    /// </summary>
    /// <typeparam name="T">Aggregate type</typeparam>
    /// <param name="aggregate">The aggregate to save</param>
    Task SaveAsync<T>(T aggregate) where T : AggregateRoot;
}