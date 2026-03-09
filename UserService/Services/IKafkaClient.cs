using UserService.Models.BrokerMessages;

namespace UserService.Services;

public interface IKafkaClient
{
    Task<IEnumerable<CallMadeMessage>> ConsumeCallMadeAsync();
    Task<IEnumerable<BalanceUpdateMessage>> ConsumeBalanceUpdateAsync();
    Task<IEnumerable<TariffUpdateMessage>> ConsumeTariffUpdateAsync();
}