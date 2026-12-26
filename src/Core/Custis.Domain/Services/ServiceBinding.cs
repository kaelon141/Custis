using Custis.Domain.Credentials;
using Custis.Domain.Projects;

namespace Custis.Domain.Services;

public sealed record ServiceBinding(ProjectId ProjectId, string ServiceName, CredentialId CredentialId);
