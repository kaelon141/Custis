using System.Security.Cryptography.X509Certificates;

namespace Custis.Application.Certificates;

public interface ICertificateAuthorityStore
{
    Task<X509Certificate2> GetOrCreateAsync(CancellationToken token);
}
