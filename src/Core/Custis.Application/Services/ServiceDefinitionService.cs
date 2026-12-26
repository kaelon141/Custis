using Custis.Domain.Services;

namespace Custis.Application.Services;

public sealed class ServiceDefinitionService(IServiceRepository services)
{
    public Task RegisterAsync(ServiceDefinition definition, CancellationToken token = default)
    {
        ArgumentNullException.ThrowIfNull(definition);
        return services.AddAsync(definition, token);
    }
}
