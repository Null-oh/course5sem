using UserService.Models;

namespace UserService.Services;

public interface IUserService
{
    Task<UserIdentity> Register(RegisterContract model);
    Task<UserIdentity?> Login(LoginContract model);
    Task<UserContract?> GetUserInfo(string userId);
    Task<List<UserContract>> GetAllUsers();
}