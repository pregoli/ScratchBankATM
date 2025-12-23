using ScratchBankATM.Application.Commands;

namespace ScratchBankATM.Application.Queries;

public record GetBankAccountTransactionsQuery
{
    public Guid AccountId { get; init; }

    public GetBankAccountTransactionsQuery()
    {
    }

    public GetBankAccountTransactionsQuery(Guid accountId)
    {
        AccountId = accountId;
    }
}
