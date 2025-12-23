using ScratchBankATM.Domain.Exceptions;
using ScratchBankATM.Infrastructure.EventStore;
using ScratchBankATM.Infrastructure.Messaging.Settings;
using ScratchBankATM.Infrastructure.Projections.Balance;
using ScratchBankATM.SharedKernel.IntegrationEvents;
using Microsoft.Extensions.DependencyInjection;
using Paramore.Brighter;
using Paramore.Brighter.Extensions.DependencyInjection;
using Paramore.Brighter.Extensions.Hosting;
using Paramore.Brighter.MessagingGateway.AzureServiceBus;
using Paramore.Brighter.MessagingGateway.AzureServiceBus.ClientProvider;
using Paramore.Brighter.MsSql;
using Paramore.Brighter.MsSql.EntityFrameworkCore;
using Paramore.Brighter.Outbox.MsSql;
using Paramore.Brighter.ServiceActivator.Extensions.DependencyInjection;
using Paramore.Brighter.ServiceActivator.Extensions.Hosting;
using Polly;
using Polly.Registry;

namespace ScratchBankATM.Infrastructure.Messaging.Configurations;

public static class BrighterConfiguration
{
    public static void ConfigureBrighterPublisher(
        this IServiceCollection services,
        bool isDevelopment,
        AzureServiceBusSettings asbSettings,
        string dbConnectionString,
        bool useMsi)
    {
        var policyRegistry = CreatePolicyRegistry();
        var asbClientProvider = new ServiceBusConnectionStringClientProvider(asbSettings.ConnectionString);
        var producerRegistry = CreateProducerRegistry(asbClientProvider, asbSettings);
        var outboxSettings = new MsSqlConfiguration(dbConnectionString, "BrighterOutbox");
        var outboxType = typeof(MsSqlSqlAuthConnectionProvider);

        services
            .AddBrighter(opt =>
            {
                opt.PolicyRegistry = policyRegistry;
                opt.CommandProcessorLifetime = ServiceLifetime.Scoped;
            })
            .UseExternalBus(producerRegistry)
            .UseMsSqlOutbox(outboxSettings, outboxType)
            .UseMsSqlTransactionConnectionProvider(typeof(MsSqlEntityFrameworkCoreConnectionProvider<EventStoreDbContext>))
            .UseOutboxSweeper(options =>
            {
                options.TimerInterval = 1;
                options.BatchSize = 5;
                options.MinimumMessageAge = 1000;
                options.UseBulk = true;
            })
            .MapperRegistry(registry =>
            {
                registry.RegisterMapper<AccountCreatedIntegrationEvent>();
                registry.RegisterMapper<AccountTransactionCompletedIntegrationEvent>();
                registry.RegisterMapper<AccountDeactivatedIntegrationEvent>();
            })
            .AutoFromAssemblies(typeof(Application.Handlers.CreateBankAccountCommandHandler).Assembly);
    }

    public static void ConfigureBrighterConsumer(
        this IServiceCollection services,
        bool isDevelopment,
        AzureServiceBusSettings asbSettings,
        bool useMsi)
    {
        var policyRegistry = CreatePolicyRegistry();
        var asbClientProvider = new ServiceBusConnectionStringClientProvider(asbSettings.ConnectionString);
        var consumerFactory = new AzureServiceBusConsumerFactory(asbClientProvider);

        services
            .AddBrighter(opt =>
            {
                opt.PolicyRegistry = policyRegistry;
                opt.CommandProcessorLifetime = ServiceLifetime.Scoped;
            })
            .MapperRegistry(registry =>
            {
                registry.RegisterMapper<AccountCreatedIntegrationEvent>();
                registry.RegisterMapper<AccountTransactionCompletedIntegrationEvent>();
                registry.RegisterMapper<AccountDeactivatedIntegrationEvent>();
            })
            .AutoFromAssemblies(typeof(BalanceAccountCreatedProjectionHandler).Assembly);

        services.AddHostedService<ServiceActivatorHostedService>();
        services.AddServiceActivator(options =>
        {
            var subscriptionConfig = new AzureServiceBusSubscriptionConfiguration
            {
                LockDuration = TimeSpan.FromMinutes(2)
            };

            options.Subscriptions = new List<AzureServiceBusSubscription>()
            {
                new AzureServiceBusSubscription<AccountCreatedIntegrationEvent>(
                    new SubscriptionName("atm.account.created"),
                    channelName: new ChannelName("ScratchBankATM.Worker"),
                    routingKey: new RoutingKey($"{asbSettings.Environment}.atm.account.created".ToLower()),
                    noOfPerformers: 2,
                    timeoutInMilliseconds: 400,
                    makeChannels: OnMissingChannel.Create,
                    requeueCount: 3,
                    isAsync: true,
                    requeueDelayInMs: (int)TimeSpan.FromSeconds(30).TotalMilliseconds,
                    subscriptionConfiguration: subscriptionConfig),

                new AzureServiceBusSubscription<AccountTransactionCompletedIntegrationEvent>(
                    new SubscriptionName("atm.account.transaction.completed"),
                    channelName: new ChannelName("ScratchBankATM.Worker"),
                    routingKey: new RoutingKey($"{asbSettings.Environment}.atm.account.transaction.completed".ToLower()),
                    noOfPerformers: 2,
                    timeoutInMilliseconds: 400,
                    makeChannels: OnMissingChannel.Create,
                    requeueCount: 3,
                    isAsync: true,
                    requeueDelayInMs: (int)TimeSpan.FromSeconds(30).TotalMilliseconds,
                    subscriptionConfiguration: subscriptionConfig),

                new AzureServiceBusSubscription<AccountDeactivatedIntegrationEvent>(
                    new SubscriptionName("atm.account.deactivated"),
                    channelName: new ChannelName("ScratchBankATM.Worker"),
                    routingKey: new RoutingKey($"{asbSettings.Environment}.atm.account.deactivated".ToLower()),
                    noOfPerformers: 2,
                    timeoutInMilliseconds: 400,
                    makeChannels: OnMissingChannel.Create,
                    requeueCount: 3,
                    isAsync: true,
                    requeueDelayInMs: (int)TimeSpan.FromSeconds(30).TotalMilliseconds,
                    subscriptionConfiguration: subscriptionConfig)
            };

            var channelFactory = new AzureServiceBusChannelFactory(consumerFactory);
            options.ChannelFactory = new ChannelFactoryWrapper(channelFactory);
            options.UseScoped = true;
        });
    }

    private static PolicyRegistry CreatePolicyRegistry()
    {
        var syncRetryPolicy = Policy
            .Handle<Exception>()
            .WaitAndRetry(retryCount: 3, sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));

        var asyncRetryPolicy = Policy
            .Handle<Exception>()
            .WaitAndRetryAsync(retryCount: 3, sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));

        var concurrencyRetryPolicy = Policy
            .Handle<ConcurrencyException>()
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromMilliseconds(100 * Math.Pow(2, retryAttempt)),
                onRetry: (exception, timespan, retryCount, context) =>
                {
                    var concurrencyEx = exception as ConcurrencyException;
                    var aggregateId = concurrencyEx?.AggregateId ?? Guid.Empty;

                    Console.WriteLine($"CONCURRENCY CONFLICT - Retry {retryCount}/3 after {timespan.TotalMilliseconds}ms");
                    Console.WriteLine($"  AggregateId: {aggregateId}");
                }
            );

        var syncCircuitBreakerPolicy = Policy
            .Handle<Exception>()
            .CircuitBreaker(exceptionsAllowedBeforeBreaking: 5, durationOfBreak: TimeSpan.FromMinutes(1),
                onBreak: (ex, breakDelay) => Console.WriteLine($"Circuit broken for {breakDelay.TotalMilliseconds}ms due to: {ex.Message}"),
                onReset: () => Console.WriteLine("Circuit reset"),
                onHalfOpen: () => Console.WriteLine("Circuit half-open"));

        var asyncCircuitBreakerPolicy = Policy
            .Handle<Exception>()
            .CircuitBreakerAsync(exceptionsAllowedBeforeBreaking: 5, durationOfBreak: TimeSpan.FromMinutes(1),
                onBreak: (ex, breakDelay) => Console.WriteLine($"Circuit broken for {breakDelay.TotalMilliseconds}ms due to: {ex.Message}"),
                onReset: () => Console.WriteLine("Circuit reset"),
                onHalfOpen: () => Console.WriteLine("Circuit half-open"));

        return new PolicyRegistry
        {
            { CommandProcessor.RETRYPOLICY, syncRetryPolicy },
            { CommandProcessor.CIRCUITBREAKER, syncCircuitBreakerPolicy },
            { CommandProcessor.RETRYPOLICYASYNC, asyncRetryPolicy },
            { CommandProcessor.CIRCUITBREAKERASYNC, asyncCircuitBreakerPolicy },
            { "RetryPolicy", asyncRetryPolicy },
            { "ConcurrencyRetryPolicy", concurrencyRetryPolicy }
        };
    }

    private static IAmAProducerRegistry CreateProducerRegistry(ServiceBusConnectionStringClientProvider asbClientProvider, AzureServiceBusSettings asbSettings)
    {
        return new AzureServiceBusProducerRegistryFactory(asbClientProvider, new AzureServiceBusPublication[]
        {
            new() { MakeChannels = OnMissingChannel.Validate, Topic = new RoutingKey("default") },
            new() { MakeChannels = OnMissingChannel.Validate, Topic = new RoutingKey($"{asbSettings.Environment}.atm.account.created") },
            new() { MakeChannels = OnMissingChannel.Validate, Topic = new RoutingKey($"{asbSettings.Environment}.atm.account.transaction.completed") },
            new() { MakeChannels = OnMissingChannel.Validate, Topic = new RoutingKey($"{asbSettings.Environment}.atm.account.deactivated") }
        }).Create();
    }
}