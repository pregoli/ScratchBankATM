using Paramore.Brighter;
using System.Diagnostics;
using System.Text.Json.Serialization;

namespace ScratchBankATM.SharedKernel.IntegrationEvents;

public abstract record ScratchBankATMEvent : IRequest
{
    public Guid Id { get; set; }
    public DateTime TimeStamp { get; set; } = DateTime.UtcNow;
    public int Version { get; set; }

    [JsonIgnore]
    public Activity? Span { get; set; }

    protected ScratchBankATMEvent()
    {
        Id = Guid.NewGuid();
    }

    protected ScratchBankATMEvent(Guid id)
    {
        Id = id;
    }
}
