using Microsoft.AspNetCore.Http;
using ScratchBankATM.Domain.Exceptions;

public class AccountNotActiveException : DomainException
{
    public Guid AccountId { get; }

    public AccountNotActiveException(Guid accountId)
        : base($"Cannot perform operations on inactive account: {accountId}")
    {
        AccountId = accountId;
    }

    public override int StatusCode => StatusCodes.Status409Conflict;
    public override string Title => "Account Not Active";
    public override string ErrorCode => "ACCOUNT_NOT_ACTIVE";
}
