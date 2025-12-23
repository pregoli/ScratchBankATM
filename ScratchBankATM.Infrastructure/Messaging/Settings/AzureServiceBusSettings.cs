namespace ScratchBankATM.Infrastructure.Messaging.Settings;

public class AzureServiceBusSettings
{
    public string ConnectionString { get; set; }
    public string Endpoint { get; set; }
    public string Environment { get; set; } = "dev";
}
