using CallService.Models;

namespace CallService.Services;

public interface ICallService
{
    Task MakeCall(MakeCallContract model);
    Task<List<CallContract>> GetCalls(CallContract filter);
}