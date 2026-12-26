using Custis.Domain.Policies;

namespace Custis.Application.Policies;

public sealed class PolicyValidator
{
    public void Validate(AccessProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentException.ThrowIfNullOrWhiteSpace(profile.Name);
        if (profile.ProjectId == default || profile.Policy is null)
            throw new ArgumentException("Missing project or policy.", nameof(profile));

        foreach (var rule in profile.Policy.AllowedRequests)
        {
            if (rule?.Destination is null || string.IsNullOrEmpty(rule.Method) ||
                !rule.Method.All(char.IsAsciiLetterUpper) || string.IsNullOrEmpty(rule.Path) ||
                !rule.Path.StartsWith('/') || rule.Path.Contains("//") ||
                rule.Path.Split('/').Any(segment => segment is "." or "..") ||
                rule.Path.Any(c => !char.IsAsciiLetterOrDigit(c) && !"/._~-".Contains(c)))
                throw new ArgumentException("Expected an exact request rule.", nameof(profile));
        }
    }
}
