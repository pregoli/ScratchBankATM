using ScratchBankATM.Application.Commands;

namespace ScratchBankATM.Application.Queries;

public record GetBankAccountQuery
{
    public Guid AccountId { get; init; }

    public GetBankAccountQuery()
    {
    }

    public GetBankAccountQuery(Guid accountId)
    {
        AccountId = accountId;
    }
}
