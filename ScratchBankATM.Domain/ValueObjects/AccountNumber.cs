using ScratchBankATM.Domain.Exceptions;

namespace ScratchBankATM.Domain.ValueObjects;

public record AccountNumber
{
    public string Value { get; }

    private AccountNumber(string value)
    {
        Value = value;
    }

    public static AccountNumber Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidAccountNumberException(value);
        }

        if (value.Length != 10)
        {
            throw new InvalidAccountNumberLengthException(value, 10);
        }

        return new AccountNumber(value);
    }

    public override string ToString() => Value;
}
