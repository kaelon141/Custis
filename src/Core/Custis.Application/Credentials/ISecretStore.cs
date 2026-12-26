using Custis.Domain.Credentials;

namespace Custis.Application.Credentials;

public interface ISecretStore
{
    Task CreateAsync(SecretReference reference, ReadOnlyMemory<byte> value, CancellationToken token);
    // Replace must fail if the reference no longer exists.
    Task ReplaceAsync(SecretReference reference, ReadOnlyMemory<byte> value, CancellationToken token);
    Task DeleteAsync(SecretReference reference, CancellationToken token);
}
