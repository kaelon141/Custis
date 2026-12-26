using Custis.Application.Policies;

namespace Custis.Application.Proxy;

public interface IProxySupervisor
{
    Task<Guid> StartAsync(CompiledPolicy policy, CancellationToken token);
    Task StopAsync(Guid sessionId, CancellationToken token);
}
