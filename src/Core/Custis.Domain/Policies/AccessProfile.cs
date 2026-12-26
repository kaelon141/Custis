using Custis.Domain.Projects;

namespace Custis.Domain.Policies;

public sealed record AccessProfile(ProjectId ProjectId, string Name, AccessPolicy Policy);
