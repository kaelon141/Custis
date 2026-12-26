using System.Collections.Frozen;
using Custis.Domain.Policies;
using Custis.Domain.Projects;

namespace Custis.Application.Policies;

public sealed class PolicyCompiler(PolicyValidator validator)
{
    public CompiledPolicy Compile(AccessProfile profile)
    {
        validator.Validate(profile);
        return new CompiledPolicy(profile.ProjectId, profile.Policy.AllowedRequests.ToFrozenSet());
    }
}

public sealed record CompiledPolicy(ProjectId ProjectId, FrozenSet<RequestRule> AllowedRequests);
