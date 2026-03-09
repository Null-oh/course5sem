namespace CallService.Models;

public class MakeCallContract
{
    public string Caller { get; set; } = string.Empty;
    public string Reciever { get; set; } = string.Empty;
    public int Duration { get; set; }
}