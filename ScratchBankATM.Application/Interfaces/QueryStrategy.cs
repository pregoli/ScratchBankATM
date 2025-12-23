namespace ScratchBankATM.Application.Interfaces;

public enum QueryStrategy
{
    /// <summary>
    /// Use pre-built projections (fast)
    /// </summary>
    Projection,
    /// <summary>
    /// Replay events (demo/debugging/recovery)
    /// </summary>
    EventReplay,
    /// <summary>
    /// Use snapshot + recent events
    /// </summary>
    Snapshot
}