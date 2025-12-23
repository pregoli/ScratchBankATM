using Microsoft.AspNetCore.Http;

namespace ScratchBankATM.Domain.Exceptions;

public class AccountNotFoundException : DomainException
{
    public Guid AccountId { get; }
    public AccountNotFoundException(Guid id)
        : base($"Account '{id}' not found.") => AccountId = id;

    public override int StatusCode => StatusCodes.Status404NotFound;
    public override string Title => "Account Not Found";
    public override string ErrorCode => "ACCOUNT_NOT_FOUND";
}
