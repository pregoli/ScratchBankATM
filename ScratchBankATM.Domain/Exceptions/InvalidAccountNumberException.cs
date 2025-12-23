using Microsoft.AspNetCore.Http;

namespace ScratchBankATM.Domain.Exceptions;

public class InvalidAccountNumberException : DomainException
{
    public string? ProvidedAccountNumber { get; }

    public InvalidAccountNumberException(string? providedAccountNumber)
        : base($"Account number cannot be empty. Provided: '{providedAccountNumber}'")
    {
        ProvidedAccountNumber = providedAccountNumber;
    }

    public override int StatusCode => StatusCodes.Status400BadRequest;
    public override string Title => "Invalid Account Number";
    public override string ErrorCode => "INVALID_ACCOUNT_NUMBER";
}
