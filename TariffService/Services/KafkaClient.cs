using Confluent.Kafka;
using System.Text.Json;

namespace TariffService.Services;

public class KafkaClient : IKafkaClient, IDisposable
{
    private readonly IProducer<string, TariffUpdateMessage> _producer;
    private readonly string _topic;
    private readonly ILogger<KafkaClient> _logger;

    public KafkaClient(IConfiguration configuration, ILogger<KafkaClient> logger)
    {
        _logger = logger;
        _topic = "tariff-update-events";

        var config = new ProducerConfig
        {
            BootstrapServers = configuration["Kafka:BootstrapServers"] ?? "localhost:9092",
            ClientId = "tariff-service-producer",
            Acks = Acks.All
        };

        var producerBuilder = new ProducerBuilder<string, TariffUpdateMessage>(config)
            .SetKeySerializer(Serializers.Utf8)
            .SetValueSerializer(new JsonSerializer<TariffUpdateMessage>());

        _producer = producerBuilder.Build();
        _logger.LogInformation($"Kafka producer initialized for topic: {_topic}");
    }

    public async Task ProduceTariffUpdate(TariffUpdateMessage message)
    {
        try
        {
            var kafkaMessage = new Message<string, TariffUpdateMessage>
            {
                Key = message.UserPhone,
                Value = message
            };

            var deliveryResult = await _producer.ProduceAsync(_topic, kafkaMessage);
            _logger.LogInformation($"Tariff update message sent: {message.UserPhone} -> {message.NewTariffId}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send tariff update message");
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
            return JsonSerializer.SerializeToUtf8Bytes(data!);
        }
    }
}