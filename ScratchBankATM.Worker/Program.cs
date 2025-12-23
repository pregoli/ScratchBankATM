using ScratchBankATM.Infrastructure;

try
{
    IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((hostContext, services) =>
    {
        var configuration = hostContext.Configuration;

        services.AddWorkerInfrastructure(configuration);
    })
    .Build();

    await host.RunAsync();
}
catch (Exception ex)
{

    throw;
}
