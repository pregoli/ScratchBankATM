namespace ScratchBankATM.Infrastructure.EventStore.Settings;

public class SnapshotConfiguration
{
    /// <summary>
    /// Enable or disable snapshot functionality
    /// </summary>
    public bool Enabled { get; set; } = false;

    /// <summary>
    /// Create a snapshot every N events
    /// </summary>
    public int SnapshotFrequency { get; set; } = 10;

    /// <summary>
    /// Maximum number of snapshots to keep per aggregate
    /// </summary>
    public int MaxSnapshotsToKeep { get; set; } = 3;
}