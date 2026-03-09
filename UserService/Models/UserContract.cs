namespace UserService.Models;

public class UserContract
{
    public string Uid { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public float Balance { get; set; }
    public string Tariff { get; set; } = string.Empty;
}