namespace ScratchBankATM.Infrastructure.ServiceBus;

public class AzureServiceBusOptions
{
    public string ConnectionString { get; set; } = string.Empty;
    public string TopicName { get; set; } = string.Empty;
}
