using ScratchBankATM.Domain.Exceptions;

namespace ScratchBankATM.Domain.ValueObjects;

public record Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    private Money(decimal amount, string currency = "GBP")
    {
        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new InvalidCurrencyException(currency);
        }

        Amount = decimal.Round(amount, 2);
        Currency = currency;
    }

    public static Money Create(decimal amount, string currency = "GBP")
    {
        return new Money(amount, currency);
    }

    public static Money Zero => new Money(0);

    public override string ToString() => $"{Amount} {Currency}";
}
