namespace Custis.Domain.Policies;

public sealed record DestinationRule
{
    public string Host { get; }
    public int Port { get; }

    public DestinationRule(string host, int port = 443)
    {
        if (Uri.CheckHostName(host) == UriHostNameType.Unknown)
            throw new ArgumentException("Expected a single host.", nameof(host));
        ArgumentOutOfRangeException.ThrowIfLessThan(port, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(port, 65535);
        Host = host.ToLowerInvariant();
        Port = port;
    }
}
