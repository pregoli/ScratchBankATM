namespace ScratchBankATM.Domain.Exceptions;

/// <summary>
/// Thrown when an event arrives with a version that indicates missing preceding events
/// </summary>
public class EventSequenceGapException : DomainException
{
    public int ExpectedVersion { get; }
    public int ActualVersion { get; }
    public string EntityContext { get; }

    public EventSequenceGapException(string entityContext, int expectedVersion, int actualVersion)
        : base($"Missing events for {entityContext}. Expected version {expectedVersion}, got {actualVersion}")
    {
        EntityContext = entityContext;
        ExpectedVersion = expectedVersion;
        ActualVersion = actualVersion;
    }

    public EventSequenceGapException(string message) : base(message)
    {
    }

    public EventSequenceGapException(string message, Exception innerException) : base(message, innerException)
    {
    }
}

/// <summary>
/// Thrown when an event arrives out of sequence but not indicating a gap
/// </summary>
public class EventOutOfOrderException : DomainException
{
    public int CurrentVersion { get; }
    public int EventVersion { get; }
    public string EntityContext { get; }

    public EventOutOfOrderException(string entityContext, int currentVersion, int eventVersion)
        : base($"Cannot process event version {eventVersion} for {entityContext}. Current version: {currentVersion}")
    {
        EntityContext = entityContext;
        CurrentVersion = currentVersion;
        EventVersion = eventVersion;
    }

    public EventOutOfOrderException(string message) : base(message)
    {
    }

    public EventOutOfOrderException(string message, Exception innerException) : base(message, innerException)
    {
    }
}

/// <summary>
/// Result of validating event sequence for projection entities
/// </summary>
public enum EventProcessingResult
{
    /// <summary>
    /// Event can be processed normally
    /// </summary>
    CanProcess,

    /// <summary>
    /// Event has already been processed
    /// </summary>
    AlreadyProcessed,

    /// <summary>
    /// Event version indicates missing events (gap detected)
    /// </summary>
    SequenceGap,

    /// <summary>
    /// Event is out of order but not a gap
    /// </summary>
    OutOfOrder
}