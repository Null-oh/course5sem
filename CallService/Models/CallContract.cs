namespace CallService.Models;

public class CallContract
{
    public string Uid { get; set; } = string.Empty;
    public string Caller { get; set; } = string.Empty;
    public string Reciever { get; set; } = string.Empty;
    public int Duration { get; set; }
}