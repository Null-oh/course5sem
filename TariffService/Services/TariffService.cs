using Microsoft.EntityFrameworkCore;
using TariffService.Data;
using TariffService.Models;

namespace TariffService.Services;

public class TariffService : ITariffService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ILogger<TariffService> _logger;

    public TariffService(ApplicationDbContext dbContext, ILogger<TariffService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task AddTariff(AddTariffContract model)
    {
        if (string.IsNullOrWhiteSpace(model.Name))
            throw new ArgumentException("Tariff name is required");

        if (model.Internet < 0)
            throw new ArgumentException("Internet cannot be negative");

        var tariff = new Tariff
        {
            Uid = Guid.NewGuid().ToString(),
            Name = model.Name.Trim(),
            Minutes = model.Minutes,
            Messages = model.Messages,
            Internet = model.Internet,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Tariffs.Add(tariff);
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation($"Tariff added: {tariff.Name} (UID: {tariff.Uid})");
    }

    public async Task<TariffContract?> GetTariffInfo(string tariffId)
    {
        var tariff = await _dbContext.Tariffs
            .FirstOrDefaultAsync(t => t.Uid == tariffId || t.Name == tariffId);

        if (tariff == null)
            return null;

        return new TariffContract
        {
            Uid = tariff.Uid,
            Name = tariff.Name,
            Minutes = tariff.Minutes,
            Messages = tariff.Messages,
            Internet = tariff.Internet
        };
    }

    public async Task<List<TariffContract>> GetAllTariffs()
    {
        var tariffs = await _dbContext.Tariffs
            .OrderBy(t => t.Name)
            .Select(t => new TariffContract
            {
                Uid = t.Uid,
                Name = t.Name,
                Minutes = t.Minutes,
                Messages = t.Messages,
                Internet = t.Internet
            })
            .ToListAsync();

        return tariffs;
    }
}