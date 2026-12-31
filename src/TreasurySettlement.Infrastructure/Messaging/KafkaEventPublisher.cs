using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using TreasurySettlement.Application.Abstractions;

namespace TreasurySettlement.Infrastructure.Messaging;

public sealed class KafkaEventPublisher : IEventPublisher, IDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly ILogger<KafkaEventPublisher> _logger;
    private readonly string _topic;

    public KafkaEventPublisher(string bootstrapServers, string topic, ILogger<KafkaEventPublisher> logger)
    {
        _logger = logger;
        _topic = topic;
        _producer = new ProducerBuilder<string, string>(new ProducerConfig
        {
            BootstrapServers = bootstrapServers,
            Acks = Acks.All
        }).Build();
    }

    public async Task PublishAsync(string type, string payload, CancellationToken cancellationToken = default)
    {
        var result = await _producer.ProduceAsync(_topic, new Message<string, string>
        {
            Key = type,
            Value = payload
        }, cancellationToken);

        _logger.LogInformation("Evento {Type} publicado no Kafka em {Offset}", type, result.TopicPartitionOffset);
    }

    public void Dispose() => _producer.Dispose();
}
