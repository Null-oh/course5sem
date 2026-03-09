namespace TariffService.Models;

public class TariffContract
{
    public string Uid { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Minutes { get; set; }
    public int Messages { get; set; }
    public float Internet { get; set; }
}