using Microsoft.AspNetCore.Http;  // for StatusCodes

namespace ScratchBankATM.Domain.Exceptions;

public class InvalidAccountNumberLengthException : DomainException
{
    public string ProvidedAccountNumber { get; }
    public int ExpectedLength { get; }
    public int ActualLength { get; }

    public InvalidAccountNumberLengthException(string providedAccountNumber, int expectedLength)
        : base($"Account number must be exactly {expectedLength} characters long. " +
               $"Provided: '{providedAccountNumber}' (length: {providedAccountNumber.Length})")
    {
        ProvidedAccountNumber = providedAccountNumber;
        ExpectedLength = expectedLength;
        ActualLength = providedAccountNumber.Length;
    }

    public override int StatusCode => StatusCodes.Status400BadRequest;
    public override string Title => "Invalid Account Number Length";
    public override string ErrorCode => "INVALID_ACCOUNT_NUMBER_LENGTH";
}
