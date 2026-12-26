namespace Custis.Domain.Policies;

public sealed class AccessPolicy(IEnumerable<RequestRule> allowedRequests)
{
    public IReadOnlyList<RequestRule> AllowedRequests { get; } = Array.AsReadOnly(allowedRequests.ToArray());
}
