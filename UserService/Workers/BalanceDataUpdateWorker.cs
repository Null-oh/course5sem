using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using UserService.Models.BrokerMessages;
using UserService.Services;

namespace UserService.Workers;

public class BalanceDataUpdateWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<BalanceDataUpdateWorker> _logger;

    public BalanceDataUpdateWorker(
        IServiceProvider serviceProvider,
        ILogger<BalanceDataUpdateWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("BalanceDataUpdateWorker started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var kafkaClient = scope.ServiceProvider.GetRequiredService<IKafkaClient>();
                var updateService = scope.ServiceProvider.GetRequiredService<IUserDataUpdateService>();
                
                var messages = await kafkaClient.ConsumeBalanceUpdateAsync();
                
                foreach (var message in messages)
                {
                    _logger.LogInformation($"Processing balance update for user: {message.UserUid}, delta: {message.Delta}");
                    await updateService.UpdateBalance(message.UserUid, message.Delta);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in BalanceDataUpdateWorker");
            }

            await Task.Delay(2000, stoppingToken);
        }
    }
}