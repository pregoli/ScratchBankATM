using Paramore.Brighter.Extensions.DependencyInjection;
using Paramore.Brighter.MessagingGateway.AzureServiceBus;
using Paramore.Brighter;
using Paramore.Brighter.MsSql.Azure;
using Paramore.Brighter.MsSql;

namespace ScratchBankATM.Infrastructure.Messaging;

public static class BrighterUtil
{
    private const string SubscriptionName = "ScratchBank.Atm.Worker";

    public static void RegisterMapper<TEvent>(this ServiceCollectionMessageMapperRegistry registry) where TEvent : IRequest
    {
        registry.RegisterMapper(typeof(TEvent));
    }

    public static void RegisterMapper(this ServiceCollectionMessageMapperRegistry registry, Type eventType)
    {
        registry.Add(eventType, typeof(EventMapper<>).MakeGenericType(eventType));
    }

    public static Subscription CreateSubscription<T>(string environmentName, string topicName, int retries = 1, int performers = 2,
           TimeSpan? requeueDelay = null, bool isAsync = true, Action<AzureServiceBusSubscriptionConfiguration> config = null) where T : class, IRequest
    {
        var fullyQualifiedtopicName = $"{environmentName}.{topicName}".ToLower();

        System.Diagnostics.Debug.WriteLine($"Subscribing to : {fullyQualifiedtopicName}");

        var subscriptionConfig = new AzureServiceBusSubscriptionConfiguration();
        config?.Invoke(subscriptionConfig);

        return new AzureServiceBusSubscription<T>(
            new SubscriptionName(topicName),
            channelName: new ChannelName(SubscriptionName),
            routingKey: new RoutingKey(fullyQualifiedtopicName),
            noOfPerformers: performers,
            timeoutInMilliseconds: 400,
            makeChannels: OnMissingChannel.Create,
            requeueCount: retries,
            isAsync: isAsync,
            requeueDelayInMs: (int)(requeueDelay ?? TimeSpan.Zero).TotalMilliseconds,
            subscriptionConfiguration: subscriptionConfig);
    }

    public static Type ResolveOutboxType(bool isDevelopment, bool useMsi)
    {
        if (!useMsi)
        {
            return typeof(MsSqlSqlAuthConnectionProvider);
        }

        if (!isDevelopment)
        {
            return typeof(MsSqlManagedIdentityConnectionProvider);
        }

        return typeof(MsSqlVisualStudioConnectionProvider);
    }
}