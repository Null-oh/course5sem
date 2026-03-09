using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using CallService.Models;

namespace CallService.Services;

public interface IKafkaClient
{
    Task ProduceCallMade(CallMadeMessage message);
}

public class KafkaClient : IKafkaClient, IDisposable
{
    private readonly IProducer<string, CallMadeMessage> _producer;
    private readonly string _topic;
    private readonly ILogger<KafkaClient> _logger;

    public KafkaClient(IConfiguration configuration, ILogger<KafkaClient> logger)
    {
        _logger = logger;

        var config = new ProducerConfig
        {
            BootstrapServers = configuration["Kafka:BootstrapServers"],
            ClientId = "call-service-producer",
            Acks = Acks.All
        };

        _topic = configuration["Kafka:Topic"] ?? "call-made-events";

        var producerBuilder = new ProducerBuilder<string, CallMadeMessage>(config)
            .SetKeySerializer(Serializers.Utf8)
            .SetValueSerializer(new JsonSerializer<CallMadeMessage>());

        _producer = producerBuilder.Build();
        
        _logger.LogInformation($"Kafka producer initialized for topic: {_topic}");
    }

    public async Task ProduceCallMade(CallMadeMessage message)
    {
        if (message == null)
            throw new ArgumentNullException(nameof(message));

        if (string.IsNullOrEmpty(message.CallUid))
            throw new ArgumentException("CallUid cannot be null or empty");

        try
        {
            var kafkaMessage = new Message<string, CallMadeMessage>
            {
                Key = message.CallUid,
                Value = message
            };

            var deliveryResult = await _producer.ProduceAsync(_topic, kafkaMessage);

            _logger.LogInformation(
                $"Message delivered to {deliveryResult.TopicPartitionOffset}. CallUid: {message.CallUid}"
            );
        }
        catch (ProduceException<string, CallMadeMessage> ex)
        {
            _logger.LogError(ex, $"Failed to deliver message. CallUid: {message.CallUid}");
            throw;
        }
    }

    public void Dispose()
    {
        _producer?.Flush(TimeSpan.FromSeconds(5));
        _producer?.Dispose();
    }

    private class JsonSerializer<T> : ISerializer<T>
    {
        public byte[] Serialize(T data, SerializationContext context)
        {
            if (data == null) return null;
            return System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(data);
        }
    }
}