using ScratchBankATM.Domain.Exceptions;
using Microsoft.AspNetCore.Http;

public class CurrencyMismatchException : DomainException
{
    public string FirstCurrency { get; }
    public string SecondCurrency { get; }

    public CurrencyMismatchException(string firstCurrency, string secondCurrency)
        : base($"Cannot perform operation with different currencies: {firstCurrency} and {secondCurrency}")
    {
        FirstCurrency = firstCurrency;
        SecondCurrency = secondCurrency;
    }

    public override int StatusCode => StatusCodes.Status400BadRequest;
    public override string Title => "Currency Mismatch";
    public override string ErrorCode => "CURRENCY_MISMATCH";
}
