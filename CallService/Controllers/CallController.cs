using CallService.Models;
using CallService.Services;
using Microsoft.AspNetCore.Mvc;

namespace CallService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CallController : ControllerBase
{
    private readonly ICallService _callService;

    public CallController(ICallService callService)
    {
        _callService = callService;
    }

    [HttpPost("make")]
    public async Task<IActionResult> MakeCall([FromBody] MakeCallContract model)
    {
        try
        {
            await _callService.MakeCall(model);
            return Ok(new { Message = "Call created successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Error = ex.Message });
        }
    }


    [HttpGet("all")]
    public async Task<ActionResult<List<CallContract>>> GetCalls([FromQuery] CallContract filter)
    {
        try
        {
            var calls = await _callService.GetCalls(filter ?? new CallContract());
            return Ok(calls);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    [HttpGet("{uid}")]
    public async Task<ActionResult<CallContract>> GetCallByUid(string uid)
    {
        try
        {
            var contract = new CallContract { Uid = uid };
            var calls = await _callService.GetCalls(contract);
            if (calls == null || !calls.Any())
            {
                return NotFound();
            }
            
            return Ok(calls.First());
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Error = ex.Message });
        }
    }
}