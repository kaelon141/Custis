namespace Custis.Domain.Policies;

public sealed record RequestRule(DestinationRule Destination, string Method, string Path);
