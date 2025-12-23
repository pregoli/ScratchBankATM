namespace ScratchBankATM.Domain.Repository;

public interface ISnapshotStore
{
    /// <summary>
    /// Get the latest snapshot for an aggregate
    /// </summary>
    /// <typeparam name="T">Snapshot type</typeparam>
    /// <param name="aggregateId">Aggregate identifier</param>
    /// <returns>Snapshot and version if found, null otherwise</returns>
    Task<(T? snapshot, int version)?> GetLatestSnapshotAsync<T>(Guid aggregateId) where T : class;

    /// <summary>
    /// Save a new snapshot for an aggregate
    /// </summary>
    /// <typeparam name="T">Snapshot type</typeparam>
    /// <param name="aggregateId">Aggregate identifier</param>
    /// <param name="snapshot">Snapshot data</param>
    /// <param name="version">Aggregate version at time of snapshot</param>
    Task SaveSnapshotAsync<T>(Guid aggregateId, T snapshot, int version) where T : class;

    /// <summary>
    /// Remove old snapshots beyond the configured limit
    /// </summary>
    /// <param name="aggregateId">Aggregate identifier</param>
    Task CleanupOldSnapshotsAsync(Guid aggregateId);
}