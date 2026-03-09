using Microsoft.AspNetCore.Mvc;
using TariffService.Models;
using TariffService.Services;

namespace TariffService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TariffController : ControllerBase
{
    private readonly ITariffService _tariffService;
    private readonly IKafkaClient _kafkaClient;
    private readonly ILogger<TariffController> _logger;

    public TariffController(ITariffService tariffService, IKafkaClient kafkaClient, ILogger<TariffController> logger)
    {
        _tariffService = tariffService;
        _kafkaClient = kafkaClient;
        _logger = logger;
    }

    [HttpPost("add")]
    public async Task<IActionResult> AddTariff([FromBody] AddTariffContract model)
    {
        try
        {
            await _tariffService.AddTariff(model);
            return Ok(new { Message = "Tariff added successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding tariff");
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    [HttpGet("{tariffId}")]
    public async Task<ActionResult<TariffContract>> GetTariffInfo(string tariffId)
    {
        try
        {
            var tariff = await _tariffService.GetTariffInfo(tariffId);
            if (tariff == null)
                return NotFound(new { Message = "Tariff not found" });
            
            return Ok(tariff);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error getting tariff info for ID: {tariffId}");
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    [HttpPut("users/{tariffId}")]
    public async Task<IActionResult> UpdateUserTariff(string tariffId, [FromBody] UpdateUserTariffRequest request)
    {
        try
        {
            var message = new TariffUpdateMessage
            {
                UserPhone = request.UserPhone,
                NewTariffId = tariffId,
                Timestamp = DateTime.UtcNow
            };

            await _kafkaClient.ProduceTariffUpdate(message);
            return Ok(new { Message = "Запрос на обновление тарифа отправлен" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user tariff");
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    [HttpGet("all")]
    public async Task<ActionResult<List<TariffContract>>> GetAllTariffs()
    {
        try
        {
            var tariffs = await _tariffService.GetAllTariffs();
            return Ok(tariffs);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all tariffs");
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    [HttpPost("users/update")]
    public async Task<IActionResult> UpdateUserTariffByName([FromBody] UpdateUserTariffByNameRequest request)
    {
        try
        {
            _logger.LogInformation($" Получен запрос: телефон={request.UserPhone}, тариф={request.TariffName}");
            
            var tariff = await _tariffService.GetTariffInfo(request.TariffName);
            if (tariff == null) 
            {
                _logger.LogWarning($" Тариф '{request.TariffName}' не найден");
                return NotFound(new { Error = "Тариф не найден" });
            }
            
            _logger.LogInformation($" Найден тариф: {tariff.Uid}");

            var message = new TariffUpdateMessage
            {
                UserPhone = request.UserPhone,
                NewTariffId = tariff.Uid,
                Timestamp = DateTime.UtcNow
            };

            await _kafkaClient.ProduceTariffUpdate(message);
            _logger.LogInformation($" Отправлено в Kafka: {request.UserPhone} -> {tariff.Uid}");

            return Ok(new { Message = "Запрос на обновление тарифа отправлен" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user tariff");
            return StatusCode(500, new { Error = ex.Message });
        }
    }


}

public class UpdateUserTariffRequest
{
    public string UserPhone { get; set; } = string.Empty;
}

public class UpdateUserTariffByNameRequest
{
    public string UserPhone { get; set; } = string.Empty;
    public string TariffName { get; set; } = string.Empty;
}