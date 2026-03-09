using Microsoft.EntityFrameworkCore;
using UserService.Data;
using UserService.Models;

namespace UserService.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly Helpers.JwtHelper _jwtHelper;
    private readonly ILogger<UserService> _logger;

    public UserService(
        ApplicationDbContext dbContext, 
        Helpers.JwtHelper jwtHelper,
        ILogger<UserService> logger)
    {
        _dbContext = dbContext;
        _jwtHelper = jwtHelper;
        _logger = logger;
    }

    public async Task<UserIdentity> Register(RegisterContract model)
    {
        if (string.IsNullOrWhiteSpace(model.PhoneNumber))
            throw new ArgumentException("Phone number is required");
        
        if (string.IsNullOrWhiteSpace(model.Password) || model.Password.Length < 6)
            throw new ArgumentException("Password must be at least 6 characters");

        var existingUser = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.PhoneNumber == model.PhoneNumber);
        
        if (existingUser != null)
            throw new InvalidOperationException("User with this phone number already exists");

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(model.Password);

        var user = new User
        {
            Uid = Guid.NewGuid().ToString(),
            Name = model.Name?.Trim() ?? string.Empty,
            PhoneNumber = model.PhoneNumber.Trim(),
            PasswordHash = passwordHash,
            Balance = 0.0f,
            TariffId = "0",
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation($"User registered: {user.PhoneNumber} (UID: {user.Uid})");

        var token = _jwtHelper.GenerateToken(user.Uid, user.PhoneNumber);

        return new UserIdentity
        {
            Uid = user.Uid,
            Token = token
        };
    }

    public async Task<UserIdentity?> Login(LoginContract model)
    {
        if (string.IsNullOrWhiteSpace(model.PhoneNumber) || string.IsNullOrWhiteSpace(model.Password))
            return null;

        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.PhoneNumber == model.PhoneNumber);
        
        if (user == null)
            return null;

        if (!BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
            return null;

        _logger.LogInformation($"User logged in: {user.PhoneNumber}");

        var token = _jwtHelper.GenerateToken(user.Uid, user.PhoneNumber);

        return new UserIdentity
        {
            Uid = user.Uid,
            Token = token
        };
    }

    public async Task<UserContract?> GetUserInfo(string userId)
    {
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Uid == userId || u.PhoneNumber == userId);
        
        if (user == null)
            return null;

        return new UserContract
        {
            Uid = user.Uid,
            Name = user.Name,
            PhoneNumber = user.PhoneNumber,
            Balance = user.Balance,
            Tariff = user.TariffId
        };
    }

    public async Task<List<UserContract>> GetAllUsers()
    {
        return await _dbContext.Users
            .Select(u => new UserContract
            {
                Uid = u.Uid,
                Name = u.Name,
                PhoneNumber = u.PhoneNumber,
                Balance = u.Balance,
                Tariff = u.TariffId
            })
            .ToListAsync();
    }
}