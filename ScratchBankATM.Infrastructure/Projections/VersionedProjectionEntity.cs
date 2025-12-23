using ScratchBankATM.Domain.Exceptions;

namespace ScratchBankATM.Infrastructure.Projections;

public abstract class VersionedProjectionEntity
{
    public int Version { get; protected set; }

    protected bool IsEventAlreadyProcessed(int eventVersion) => Version == eventVersion;
    protected bool CanAcceptEvent(int eventVersion) => Version == eventVersion - 1;
    protected bool HasSequenceGap(int eventVersion) => eventVersion > Version + 1;

    protected EventProcessingResult ValidateEventSequence(int eventVersion)
    {
        if (IsEventAlreadyProcessed(eventVersion))
            return EventProcessingResult.AlreadyProcessed;

        if (HasSequenceGap(eventVersion))
            return EventProcessingResult.SequenceGap;

        if (CanAcceptEvent(eventVersion))
            return EventProcessingResult.CanProcess;

        return EventProcessingResult.OutOfOrder;
    }

    protected void ValidateAndThrowIfInvalid(int eventVersion, string entityContext)
    {
        var result = ValidateEventSequence(eventVersion);

        switch (result)
        {
            case EventProcessingResult.AlreadyProcessed:
                return;

            case EventProcessingResult.SequenceGap:
                throw new EventSequenceGapException(
                    $"Missing events for {entityContext}. Expected version {Version + 1}, got {eventVersion}");

            case EventProcessingResult.OutOfOrder:
                throw new EventOutOfOrderException(
                    $"Cannot process event version {eventVersion} for {entityContext}. Current version: {Version}");
        }
    }
}

public enum EventProcessingResult
{
    CanProcess,
    AlreadyProcessed,
    SequenceGap,
    OutOfOrder
}
