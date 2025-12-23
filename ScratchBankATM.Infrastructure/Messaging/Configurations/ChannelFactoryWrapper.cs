using Microsoft.Extensions.Logging;
using Paramore.Brighter.Logging;
using Paramore.Brighter;

namespace ScratchBankATM.Infrastructure.Messaging.Configurations;

public class ChannelFactoryWrapper : IAmAChannelFactory
{
    private readonly IAmAChannelFactory _inner;

    public ChannelFactoryWrapper(IAmAChannelFactory inner)
    {
        _inner = inner;
    }

    public IAmAChannel CreateChannel(Subscription subscription)
    {
        var channel = _inner.CreateChannel(subscription);
        return new ChannelWrapper(channel, subscription.Name.Value);
    }

    public class ChannelWrapper : IAmAChannel
    {
        private readonly IAmAChannel _inner;
        private readonly string _topicName;
        private readonly ILogger _logger = ApplicationLogging.CreateLogger<ChannelWrapper>();

        public ChannelWrapper(IAmAChannel inner,
            string topicName)
        {
            _inner = inner;
            _topicName = topicName;
        }

        public ChannelName Name => _inner.Name;

        public void Acknowledge(Message message) => _inner.Acknowledge(message);

        public void Dispose() => _inner.Dispose();

        public void Enqueue(params Message[] message) => _inner.Enqueue(message);

        public void Purge() => _inner.Purge();

        public Message Receive(int timeoutinMilliseconds) => _inner.Receive(timeoutinMilliseconds);

        public void Reject(Message message)
        {
            _logger.LogError("[DEADLETTER] {TopicName} {MessageId}", _topicName, message.Id);
            _inner.Reject(message);
        }

        public bool Requeue(Message message, int delayMilliseconds = 0) => _inner.Requeue(message, delayMilliseconds);

        public void Stop() => _inner.Stop();
    }

}
