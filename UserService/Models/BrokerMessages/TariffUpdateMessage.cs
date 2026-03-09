namespace UserService.Models.BrokerMessages;

public class TariffUpdateMessage
{
    public string UserPhone { get; set; } = string.Empty;
    public string NewTariffId { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}