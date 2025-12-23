using Microsoft.AspNetCore.Http;

namespace ScratchBankATM.Domain.Exceptions;

public interface IHasErrorInfo
{
    int StatusCode { get; }
    string Title { get; }
    string ErrorCode { get; }
    bool IsRetryable { get; }
    string? RetryAdvice { get; }
}

public abstract class DomainException : Exception, IHasErrorInfo
{
    protected DomainException(string message) : base(message) { }

    protected DomainException(string message, Exception innerException)
            : base(message, innerException)
    { }

    public virtual int StatusCode => StatusCodes.Status400BadRequest;
    public virtual string Title => "Domain Validation Failed";
    public virtual string ErrorCode => "DOMAIN_VALIDATION_FAILED";
    public virtual bool IsRetryable => false;
    public virtual string? RetryAdvice => null;
}
