using Microsoft.AspNetCore.Http;

namespace ScratchBankATM.Domain.Exceptions;

public class WithdrawalAmountMustBePositiveException : DomainException
{
    public decimal AttemptedAmount { get; }

    public WithdrawalAmountMustBePositiveException(decimal attemptedAmount)
        : base($"Withdrawal amount must be positive. Attempted amount: {attemptedAmount}")
    {
        AttemptedAmount = attemptedAmount;
    }

    public override int StatusCode => StatusCodes.Status400BadRequest;
    public override string Title => "Invalid Withdrawal Amount";
    public override string ErrorCode => "INVALID_WITHDRAWAL_AMOUNT";
}
