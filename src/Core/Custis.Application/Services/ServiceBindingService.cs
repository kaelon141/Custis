using Custis.Application.Credentials;
using Custis.Application.Projects;
using Custis.Domain.Services;

namespace Custis.Application.Services;

public sealed class ServiceBindingService(IProjectRepository projects, IServiceRepository services,
    ICredentialRepository credentials)
{
    public async Task BindAsync(ServiceBinding binding, CancellationToken token = default)
    {
        if (!(await projects.ListAsync(token)).Any(p => p.Id == binding.ProjectId))
            throw new KeyNotFoundException("Unknown project.");
        if (await services.FindAsync(binding.ServiceName, token) is null)
            throw new KeyNotFoundException("Unknown service.");
        if (await credentials.FindAsync(binding.CredentialId, token) is not { IsRevoked: false })
            throw new InvalidOperationException("An active credential is required.");

        await services.BindAsync(binding, token);
    }
}
