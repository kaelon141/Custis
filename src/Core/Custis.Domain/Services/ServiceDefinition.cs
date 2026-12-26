using Custis.Domain.Policies;
using Custis.Domain.Services.Authentication;

namespace Custis.Domain.Services;

public sealed record ServiceDefinition
{
    public string Name { get; }
    public DestinationRule Destination { get; }
    public AuthenticationDefinition Authentication { get; }

    public ServiceDefinition(string name, DestinationRule destination, AuthenticationDefinition authentication)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(authentication);
        Name = name.Trim();
        Destination = destination;
        Authentication = authentication;
    }
}
