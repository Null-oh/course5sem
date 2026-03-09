namespace TariffService.Models;

public class AddTariffContract
{
    public string Name { get; set; } = string.Empty;
    public int Minutes { get; set; }
    public int Messages { get; set; }
    public float Internet { get; set; }
}