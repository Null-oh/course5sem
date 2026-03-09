using TariffService.Models;

namespace TariffService.Services;

public interface ITariffService
{
    Task AddTariff(AddTariffContract model);
    Task<TariffContract?> GetTariffInfo(string tariffId);
    Task<List<TariffContract>> GetAllTariffs();
}