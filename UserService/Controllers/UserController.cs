using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserService.Models;
using UserService.Services;

namespace UserService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UserController> _logger;

    public UserController(IUserService userService, ILogger<UserController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserIdentity>> Register([FromBody] RegisterContract model)
    {
        try
        {
            var identity = await _userService.Register(model);
            return Ok(identity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during user registration");
            return BadRequest(new { Error = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<UserIdentity>> Login([FromBody] LoginContract model)
    {
        try
        {
            var identity = await _userService.Login(model);
            if (identity == null)
                return Unauthorized(new { Error = "Invalid credentials" });
            
            return Ok(identity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during user login");
            return BadRequest(new { Error = ex.Message });
        }
    }

    [Authorize]
    [HttpGet("{userId}")]
    public async Task<ActionResult<UserContract>> GetUserInfo(string userId)
    {
        try
        {
            var user = await _userService.GetUserInfo(userId);
            if (user == null)
                return NotFound(new { Error = "User not found" });
            
            return Ok(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error getting user info for ID: {userId}");
            return BadRequest(new { Error = ex.Message });
        }
    }

    [Authorize]
    [HttpGet("all")]
    public async Task<ActionResult<List<UserContract>>> GetAllUsers()
    {
        var users = await _userService.GetAllUsers();
        return Ok(users);
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserContract>> GetCurrentUser()
    {
        try
        {
            var userId = User.FindFirst("uid")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            
            var user = await _userService.GetUserInfo(userId);
            if (user == null)
                return NotFound();
            
            return Ok(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting current user info");
            return BadRequest(new { Error = ex.Message });
        }
    }

    [HttpGet("health")]
    [AllowAnonymous]
    public IActionResult Health()
    {
        return Ok(new { status = "healthy" });
    }
}