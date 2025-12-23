using Microsoft.AspNetCore.Http;

namespace ScratchBankATM.Domain.Exceptions;

public class DepositAmountMustBePositiveException : DomainException
{
    public decimal AttemptedAmount { get; }

    public DepositAmountMustBePositiveException(decimal attemptedAmount)
        : base($"Deposit amount must be positive. Attempted amount: {attemptedAmount}")
    {
        AttemptedAmount = attemptedAmount;
    }

    public override int StatusCode => StatusCodes.Status400BadRequest;
    public override string Title => "Invalid Deposit Amount";
    public override string ErrorCode => "INVALID_DEPOSIT_AMOUNT";
}
