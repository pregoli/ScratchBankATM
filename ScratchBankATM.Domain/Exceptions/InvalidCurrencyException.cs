using Microsoft.AspNetCore.Http;

namespace ScratchBankATM.Domain.Exceptions;

public class InvalidCurrencyException : DomainException
{
    public string? ProvidedCurrency { get; }

    public InvalidCurrencyException(string? providedCurrency)
        : base($"Currency cannot be null or empty. Provided: '{providedCurrency}'")
    {
        ProvidedCurrency = providedCurrency;
    }

    public override int StatusCode => StatusCodes.Status400BadRequest;
    public override string Title => "Invalid Currency";
    public override string ErrorCode => "INVALID_CURRENCY";
}
