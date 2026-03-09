using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using UserService.Models.BrokerMessages;

namespace UserService.Services;

public class KafkaClient : IKafkaClient, IDisposable
{
    private readonly IConsumer<string, CallMadeMessage> _callMadeConsumer;
    private readonly IConsumer<string, BalanceUpdateMessage> _balanceUpdateConsumer;
    private readonly IConsumer<string, TariffUpdateMessage> _tariffUpdateConsumer;
    private readonly string _callMadeTopic;
    private readonly string _balanceUpdateTopic;
    private readonly string _tariffUpdateTopic;
    private readonly ILogger<KafkaClient> _logger;
    private bool _disposed = false;

    public KafkaClient(IConfiguration configuration, ILogger<KafkaClient> logger)
    {
        _logger = logger;

        var kafkaConfig = new ConsumerConfig
        {
            BootstrapServers = configuration["Kafka:BootstrapServers"] ?? "localhost:9092",
            GroupId = configuration["Kafka:ConsumerGroup"] ?? "user-service",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
            EnableAutoOffsetStore = false
        };

        _callMadeTopic = configuration["Kafka:Topics:CallMade"] ?? "call-made-events";
        _balanceUpdateTopic = configuration["Kafka:Topics:BalanceUpdate"] ?? "balance-update-events";
        _tariffUpdateTopic = configuration["Kafka:Topics:TariffUpdate"] ?? "tariff-update-events";

        _callMadeConsumer = new ConsumerBuilder<string, CallMadeMessage>(kafkaConfig)
            .SetKeyDeserializer(Deserializers.Utf8)
            .SetValueDeserializer(new JsonDeserializer<CallMadeMessage>())
            .Build();

        _balanceUpdateConsumer = new ConsumerBuilder<string, BalanceUpdateMessage>(kafkaConfig)
            .SetKeyDeserializer(Deserializers.Utf8)
            .SetValueDeserializer(new JsonDeserializer<BalanceUpdateMessage>())
            .Build();

        _tariffUpdateConsumer = new ConsumerBuilder<string, TariffUpdateMessage>(kafkaConfig)
            .SetKeyDeserializer(Deserializers.Utf8)
            .SetValueDeserializer(new JsonDeserializer<TariffUpdateMessage>())
            .Build();

        _callMadeConsumer.Subscribe(_callMadeTopic);
        _balanceUpdateConsumer.Subscribe(_balanceUpdateTopic);
        _tariffUpdateConsumer.Subscribe(_tariffUpdateTopic);

        _logger.LogInformation("Kafka consumers initialized for topics: {Topics}", 
            string.Join(", ", _callMadeTopic, _balanceUpdateTopic, _tariffUpdateTopic));
    }

    public async Task<IEnumerable<CallMadeMessage>> ConsumeCallMadeAsync()
    {
        var messages = new List<CallMadeMessage>();
        
        try
        {
            var consumeResult = _callMadeConsumer.Consume(TimeSpan.FromMilliseconds(100));
            
            while (consumeResult != null)
            {
                messages.Add(consumeResult.Message.Value);
                consumeResult = _callMadeConsumer.Consume(TimeSpan.FromMilliseconds(100));
            }
            
            if (messages.Any())
            {
                _callMadeConsumer.Commit();
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogDebug("Kafka call consume operation cancelled");
        }
        catch (ConsumeException ex)
        {
            _logger.LogError(ex, "Error consuming from topic: call-made-events");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in Kafka call consumer");
        }
        
        return messages;
    }


    public async Task<IEnumerable<BalanceUpdateMessage>> ConsumeBalanceUpdateAsync()
    {
        var messages = new List<BalanceUpdateMessage>();
        
        try
        {
            var consumeResult = _balanceUpdateConsumer.Consume(TimeSpan.FromMilliseconds(100));
            
            while (consumeResult != null)
            {
                messages.Add(consumeResult.Message.Value);
                consumeResult = _balanceUpdateConsumer.Consume(TimeSpan.FromMilliseconds(100));
            }
            
            if (messages.Any())
            {
                _balanceUpdateConsumer.Commit();
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogDebug("Kafka balance consume operation cancelled");
        }
        catch (ConsumeException ex)
        {
            _logger.LogError(ex, "Error consuming from topic: balance-update-events");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in Kafka balance consumer");
        }
        
        return messages;
    }


    public async Task<IEnumerable<TariffUpdateMessage>> ConsumeTariffUpdateAsync()
    {
        var messages = new List<TariffUpdateMessage>();
        
        try
        {
            var consumeResult = _tariffUpdateConsumer.Consume(TimeSpan.FromMilliseconds(100));
            
            while (consumeResult != null)
            {
                messages.Add(consumeResult.Message.Value);
                consumeResult = _tariffUpdateConsumer.Consume(TimeSpan.FromMilliseconds(100));
            }
            
            if (messages.Any())
            {
                _tariffUpdateConsumer.Commit();
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogDebug("Kafka consume operation cancelled");
        }
        catch (ConsumeException ex)
        {
            _logger.LogError(ex, "Error consuming from topic: tariff-update-events");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in Kafka consumer");
        }
        
        return messages;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                _callMadeConsumer?.Close();
                _callMadeConsumer?.Dispose();
                
                _balanceUpdateConsumer?.Close();
                _balanceUpdateConsumer?.Dispose();
                
                _tariffUpdateConsumer?.Close();
                _tariffUpdateConsumer?.Dispose();
            }
            _disposed = true;
        }
    }

    private class JsonDeserializer<T> : IDeserializer<T>
    {
        public T Deserialize(ReadOnlySpan<byte> data, bool isNull, SerializationContext context)
        {
            if (isNull) return default!;
            return System.Text.Json.JsonSerializer.Deserialize<T>(data)!;
        }
    }
}