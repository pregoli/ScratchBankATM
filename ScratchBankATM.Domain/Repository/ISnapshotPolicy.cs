namespace ScratchBankATM.Domain.Repository;

public interface ISnapshotPolicy
{
    /// <summary>
    /// Determines if a snapshot should be created for the given aggregate
    /// </summary>
    /// <typeparam name="T">Aggregate type</typeparam>
    /// <param name="aggregate">The aggregate to evaluate</param>
    /// <returns>True if a snapshot should be created, false otherwise</returns>
    bool ShouldCreateSnapshot<T>(T aggregate) where T : AggregateRoot;

    /// <summary>
    /// Determines if the aggregate type supports snapshots
    /// </summary>
    /// <typeparam name="T">Aggregate type</typeparam>
    /// <returns>True if snapshots are supported for this aggregate type</returns>
    bool SupportsSnapshots<T>() where T : AggregateRoot;
}