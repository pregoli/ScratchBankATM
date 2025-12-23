using ScratchBankATM.Application.Interfaces;
using ScratchBankATM.Domain.Repository;
using ScratchBankATM.Infrastructure.EventStore;
using ScratchBankATM.Infrastructure.EventStore.Settings;
using ScratchBankATM.Infrastructure.Messaging.Configurations;
using ScratchBankATM.Infrastructure.Messaging.Implementations;
using ScratchBankATM.Infrastructure.Messaging.Settings;
using ScratchBankATM.Infrastructure.Projections;
using ScratchBankATM.Infrastructure.Repository;
using ScratchBankATM.Infrastructure.Repository.LoadingStrategies;
using ScratchBankATM.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ScratchBankATM.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddApiInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<EventStoreDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sqlOptions => sqlOptions.MigrationsAssembly(typeof(EventStoreDbContext).Assembly.FullName)
            ));

        var serviceBusSettings = new AzureServiceBusSettings();
        configuration.GetSection("AzureServiceBus").Bind(serviceBusSettings);
        services.Configure<AzureServiceBusSettings>(configuration.GetSection("AzureServiceBus"));
        services.Configure<SnapshotConfiguration>(configuration.GetSection("SnapshotConfiguration"));

        services.AddScoped<IAggregateLoadingStrategyFactory, AggregateLoadingStrategyFactory>();
        services.AddScoped<SnapshotLoadingStrategy>();
        services.AddScoped(typeof(EventReplayLoadingStrategy<>));

        services.AddScoped<IEventStore, EfEventStore>();
        services.AddScoped<IProjectionStore, EfProjectionStore>();
        services.AddScoped<ISnapshotStore, EfSnapshotStore>();
        services.AddScoped<ISnapshotPolicy, ConfigurableSnapshotPolicy>();
        services.AddScoped<IIntegrationEventPublisher, IntegrationEventPublisher>();
        services.AddScoped<IAggregateRepository, AggregateRepository>();
        services.AddScoped<IBankAccountQueryService, BankAccountQueryService>();

        var isDevelopment = configuration["Environment"] == "Development";
        services.ConfigureBrighterPublisher(
            isDevelopment,
            serviceBusSettings,
            configuration.GetConnectionString("DefaultConnection"),
            useMsi: false
        );

        return services;
    }

    public static IServiceCollection AddWorkerInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<EventStoreDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sqlOptions => sqlOptions.MigrationsAssembly(typeof(EventStoreDbContext).Assembly.FullName)
            ));

        var serviceBusSettings = new AzureServiceBusSettings();
        configuration.GetSection("AzureServiceBus").Bind(serviceBusSettings);
        services.Configure<AzureServiceBusSettings>(configuration.GetSection("AzureServiceBus"));

        services.AddScoped<IAggregateLoadingStrategyFactory, AggregateLoadingStrategyFactory>();
        services.AddScoped<SnapshotLoadingStrategy>();
        services.AddScoped(typeof(EventReplayLoadingStrategy<>));

        services.AddScoped<IEventStore, EfEventStore>();
        services.AddScoped<ISnapshotStore, EfSnapshotStore>();
        services.AddScoped<ISnapshotPolicy, ConfigurableSnapshotPolicy>();
        services.AddScoped<IIntegrationEventPublisher, IntegrationEventPublisher>();
        services.AddScoped<IAggregateRepository, AggregateRepository>();

        var isDevelopment = configuration["Environment"] == "Development";

        services.ConfigureBrighterConsumer(
            isDevelopment,
            serviceBusSettings,
            useMsi: false
        );

        return services;
    }
}