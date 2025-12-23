using Microsoft.AspNetCore.Http;

namespace ScratchBankATM.Domain.Exceptions;

public class InsufficientFundsException : DomainException
{
    public Guid AccountId { get; }
    public decimal RequestedAmount { get; }
    public decimal AvailableBalance { get; }

    public InsufficientFundsException(Guid accountId, decimal requestedAmount, decimal availableBalance)
        : base($"Insufficient funds in account {accountId}. Requested: {requestedAmount}, Available: {availableBalance}")
    {
        AccountId = accountId;
        RequestedAmount = requestedAmount;
        AvailableBalance = availableBalance;
    }

    public override int StatusCode => StatusCodes.Status400BadRequest;
    public override string Title => "Insufficient Funds";
    public override string ErrorCode => "INSUFFICIENT_FUNDS";
}
