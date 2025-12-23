namespace ScratchBankATM.Application.Queries;

public record GetBankAccountAuditQuery
{
    public Guid AccountId { get; init; }

    public GetBankAccountAuditQuery()
    {
    }

    public GetBankAccountAuditQuery(Guid accountId)
    {
        AccountId = accountId;
    }
}
