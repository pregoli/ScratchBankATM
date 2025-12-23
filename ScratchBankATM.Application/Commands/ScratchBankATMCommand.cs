using Paramore.Brighter;
using System.Diagnostics;
using System.Text.Json.Serialization;

namespace ScratchBankATM.Application.Commands;

public abstract record ScratchBankATMCommand : IRequest
{
    public Guid Id { get; set; }
    public DateTime TimeStamp { get; init; } = DateTime.UtcNow;

    [JsonIgnore]
    public Activity? Span { get; set; }

    protected ScratchBankATMCommand(Guid id)
    {
        Id = id;
    }
}
