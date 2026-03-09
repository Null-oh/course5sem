namespace UserService.Models.BrokerMessages;

public class BalanceUpdateMessage
{
    public string UserUid { get; set; } = string.Empty;
    public float Delta { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}