using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using UserService.Models.BrokerMessages;
using UserService.Services;
using UserService.Data;

namespace UserService.Workers;

public class TariffDataUpdateWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TariffDataUpdateWorker> _logger;

    public TariffDataUpdateWorker(
        IServiceProvider serviceProvider,
        ILogger<TariffDataUpdateWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("TariffDataUpdateWorker started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var kafkaClient = scope.ServiceProvider.GetRequiredService<IKafkaClient>();
                var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                
                var messages = await kafkaClient.ConsumeTariffUpdateAsync();
                
                foreach (var message in messages)
                {
                    _logger.LogInformation($"Processing tariff update for phone: {message.UserPhone}, tariff: {message.NewTariffId}");
                    
                    var user = await dbContext.Users
                        .FirstOrDefaultAsync(u => u.PhoneNumber == message.UserPhone);
                    
                    if (user == null)
                    {
                        _logger.LogWarning($"User with phone {message.UserPhone} not found");
                        continue;
                    }
                    
                    user.TariffId = message.NewTariffId;
                    user.UpdatedAt = DateTime.UtcNow;
                    
                    await dbContext.SaveChangesAsync();
                    _logger.LogInformation($"Updated tariff for user {message.UserPhone} to {message.NewTariffId}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in TariffDataUpdateWorker");
            }

            await Task.Delay(2000, stoppingToken);
        }
    }
}