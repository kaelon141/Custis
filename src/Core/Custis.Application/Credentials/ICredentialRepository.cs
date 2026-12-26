using Custis.Domain.Credentials;

namespace Custis.Application.Credentials;

public interface ICredentialRepository
{
    Task<Credential?> FindAsync(CredentialId id, CancellationToken token);
    Task AddAsync(Credential credential, CancellationToken token);
    Task RevokeAsync(CredentialId id, CancellationToken token);
}
