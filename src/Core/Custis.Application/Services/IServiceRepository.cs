using Custis.Domain.Services;

namespace Custis.Application.Services;

public interface IServiceRepository
{
    Task AddAsync(ServiceDefinition definition, CancellationToken token);
    Task<ServiceDefinition?> FindAsync(string name, CancellationToken token);
    Task BindAsync(ServiceBinding binding, CancellationToken token);
}
