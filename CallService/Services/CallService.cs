using CallService.Data;
using CallService.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CallService.Services;

public class CallService : ICallService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IKafkaClient _kafkaClient;
    private readonly ILogger<CallService> _logger;

    public CallService(
        ApplicationDbContext dbContext, 
        IKafkaClient kafkaClient,
        ILogger<CallService> logger)
    {
        _dbContext = dbContext;
        _kafkaClient = kafkaClient;
        _logger = logger;
    }

    public async Task MakeCall(MakeCallContract model)
    {
        var call = new Call
        {
            Uid = Guid.NewGuid().ToString(),
            Caller = model.Caller,
            Reciever = model.Reciever,
            Duration = model.Duration,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Calls.Add(call);
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation($"Call saved to DB with UID: {call.Uid}");

        //Kafka
        var message = new CallMadeMessage
        {
            CallUid = call.Uid,
            Caller = call.Caller,
            Receiver = call.Reciever,
            Duration = call.Duration
        };

        try
        {
            await _kafkaClient.ProduceCallMade(message);
            _logger.LogInformation($"Call event sent to Kafka: {call.Uid}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to send call event to Kafka: {call.Uid}");
        }
    }

    public async Task<List<CallContract>> GetCalls(CallContract filter)
    {
        var query = _dbContext.Calls.AsQueryable();

        if (!string.IsNullOrEmpty(filter.Uid))
        {
            query = query.Where(c => c.Uid == filter.Uid);
        }
        
        if (!string.IsNullOrEmpty(filter.Caller))
        {
            query = query.Where(c => c.Caller.Contains(filter.Caller));
        }
        
        if (!string.IsNullOrEmpty(filter.Reciever))
        {
            query = query.Where(c => c.Reciever.Contains(filter.Reciever));
        }
        
        if (filter.Duration > 0)
        {
            query = query.Where(c => c.Duration >= filter.Duration);
        }

        var calls = await query
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CallContract
            {
                Uid = c.Uid,
                Caller = c.Caller,
                Reciever = c.Reciever,
                Duration = c.Duration
            })
            .ToListAsync();

        return calls;
    }
}