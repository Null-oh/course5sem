namespace CallService.Models;

public class CallMadeMessage
{
    public string CallUid { get; set; } = string.Empty;
    public string Caller { get; set; } = string.Empty;
    public string Receiver { get; set; } = string.Empty;
    public int Duration { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}