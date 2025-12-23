using ScratchBankATM.Infrastructure.Messaging.Settings;
using ScratchBankATM.SharedKernel.IntegrationEvents;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Paramore.Brighter;
using System.Text.Json;

namespace ScratchBankATM.Infrastructure.Messaging;

public class EventMapper<T> : IAmAMessageMapper<T>
    where T : class, IRequest
{
    private readonly string _environmentName;
    private readonly ILogger<EventMapper<T>> _logger;

    public EventMapper(IServiceScopeFactory scopeFactory)
    {
        using var scope = scopeFactory.CreateScope();
        var settings = scope.ServiceProvider.GetRequiredService<IOptionsSnapshot<AzureServiceBusSettings>>();
        _environmentName = settings.Value.Environment;
        _logger = scope.ServiceProvider.GetRequiredService<ILogger<EventMapper<T>>>();
    }

    public Message MapToMessage(T request)
    {
        MessageType messageType;

        // Add specific handling for ScratchBankATMEvent
        if (request is ICommand)
        {
            messageType = MessageType.MT_COMMAND;
        }
        else if (request is IEvent)
        {
            messageType = MessageType.MT_EVENT;
        }
        else if (request is ScratchBankATMEvent)
        {
            // Treat ScratchBankATMEvent as an event type
            messageType = MessageType.MT_EVENT;
        }
        else
        {
            _logger.LogError("Unsupported message type: {RequestType}", typeof(T).FullName);
            throw new ArgumentException($"This message mapper cannot map type {typeof(T).FullName}", nameof(request));
        }

        var topicName = SubscriptionTopics.GetTopicName<T>(_environmentName);
        _logger.LogInformation("Mapping message type {Type} to topic {Topic}", typeof(T).Name, topicName);

        var header = new MessageHeader(messageId: request.Id, topic: topicName, messageType: messageType);
        var body = new MessageBody(JsonSerializer.Serialize(request));
        var message = new Message(header, body);
        return message;
    }

    public T MapToRequest(Message message)
    {
        try
        {
            var mappedMessage = JsonSerializer.Deserialize<T>(message.Body.Value);
            _logger.LogInformation("Successfully mapped message to request for Topic: {Topic}", message.Header.Topic);
            return mappedMessage;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error mapping message to request for Topic: {Topic}", message.Header.Topic);
            throw;
        }
    }
}