using Custis.Domain.Credentials;

namespace Custis.Application.Credentials;

public sealed class CredentialService(ICredentialRepository repository, ISecretStore secrets)
{
    public async Task<Credential> CreateAsync(string name, ReadOnlyMemory<byte> value, CancellationToken token = default)
    {
        Validate(value);
        var credential = new Credential(CredentialId.New(), name, new SecretReference(Guid.NewGuid().ToString("N")));
        await secrets.CreateAsync(credential.Secret, value, token);
        try
        {
            await repository.AddAsync(credential, token);
            return credential;
        }
        catch
        {
            await secrets.DeleteAsync(credential.Secret, CancellationToken.None);
            throw;
        }
    }

    public async Task RotateAsync(CredentialId id, ReadOnlyMemory<byte> value, CancellationToken token = default)
    {
        Validate(value);
        var credential = await FindAsync(id, token);
        if (credential.IsRevoked)
            throw new InvalidOperationException("Credential was revoked.");
        await secrets.ReplaceAsync(credential.Secret, value, token);
    }

    public async Task RevokeAsync(CredentialId id, CancellationToken token = default)
    {
        var credential = await FindAsync(id, token);
        await repository.RevokeAsync(id, token);
        await secrets.DeleteAsync(credential.Secret, CancellationToken.None);
    }

    private async Task<Credential> FindAsync(CredentialId id, CancellationToken token) =>
        await repository.FindAsync(id, token) ?? throw new KeyNotFoundException("Unknown credential.");

    private static void Validate(ReadOnlyMemory<byte> value)
    {
        if (value.IsEmpty)
            throw new ArgumentException("Empty credential.", nameof(value));
    }
}
