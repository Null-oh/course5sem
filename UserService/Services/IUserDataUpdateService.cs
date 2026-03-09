namespace UserService.Services;

public interface IUserDataUpdateService
{
    Task UpdateBalance(string uid, float delta);
    Task UpdateTariff(string uid, string newTariffUid);
}