using Microsoft.AspNetCore.Http;

namespace ScratchBankATM.Domain.Exceptions;

public class ConcurrencyException : DomainException
{
    public Guid AggregateId { get; }
    public int ExpectedVersion { get; }
    public int ActualVersion { get; }

    public ConcurrencyException(Guid aggregateId, int expectedVersion, int actualVersion)
        : base($"Concurrency conflict detected for aggregate {aggregateId}. " +
               $"Expected version {expectedVersion}, but current version is {actualVersion}. " +
               "Another process has modified this aggregate.")
    {
        AggregateId = aggregateId;
        ExpectedVersion = expectedVersion;
        ActualVersion = actualVersion;
    }

    public ConcurrencyException(Guid aggregateId, Exception innerException)
        : base($"Concurrency conflict detected for aggregate {aggregateId}. " +
               "Another process has modified this aggregate.", innerException)
    {
        AggregateId = aggregateId;
        ExpectedVersion = -1;
        ActualVersion = -1;
    }

    public override int StatusCode => StatusCodes.Status409Conflict;
    public override string Title => "Concurrency Conflict";
    public override string ErrorCode => "CONCURRENCY_CONFLICT";
    public override bool IsRetryable => true;
    public override string? RetryAdvice => "Reload the resource and retry the operation.";
}