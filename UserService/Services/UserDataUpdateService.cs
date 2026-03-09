using Microsoft.EntityFrameworkCore;
using UserService.Data;

namespace UserService.Services;

public class UserDataUpdateService : IUserDataUpdateService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ILogger<UserDataUpdateService> _logger;

    public UserDataUpdateService(
        ApplicationDbContext dbContext,
        ILogger<UserDataUpdateService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task UpdateBalance(string uid, float delta)
    {
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Uid == uid);
        
        if (user == null)
        {
            _logger.LogWarning($"User with UID {uid} not found for balance update");
            return;
        }

        user.Balance += delta;
        user.UpdatedAt = DateTime.UtcNow;
        
        await _dbContext.SaveChangesAsync();
        
        _logger.LogInformation($"Updated balance for user {uid}: {user.Balance - delta} -> {user.Balance}");
    }

    public async Task UpdateTariff(string uid, string newTariffUid)
    {
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Uid == uid);
        
        if (user == null)
        {
            _logger.LogWarning($"User with UID {uid} not found for tariff update");
            return;
        }

        user.TariffId = newTariffUid;
        user.UpdatedAt = DateTime.UtcNow;
        
        await _dbContext.SaveChangesAsync();
        
        _logger.LogInformation($"Updated tariff for user {uid} to {newTariffUid}");
    }
}