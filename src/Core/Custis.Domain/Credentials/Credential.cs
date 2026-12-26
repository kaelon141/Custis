namespace Custis.Domain.Credentials;

public sealed record Credential
{
    public CredentialId Id { get; }
    public string Name { get; }
    public SecretReference Secret { get; }
    public bool IsRevoked { get; }

    public Credential(CredentialId id, string name, SecretReference secret, bool isRevoked = false)
    {
        if (id == default)
            throw new ArgumentException("Missing credential ID.", nameof(id));
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(secret);
        Id = id;
        Name = name.Trim();
        Secret = secret;
        IsRevoked = isRevoked;
    }

    public Credential Revoke() => new(Id, Name, Secret, true);
}
