using TariffService.Models;

namespace TariffService.Services;

public interface IKafkaClient
{
    Task ProduceTariffUpdate(TariffUpdateMessage message);
}

public class TariffUpdateMessage
{
    public string UserPhone { get; set; } = string.Empty;
    public string NewTariffId { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}