namespace Custis.Domain.Credentials;

public sealed record SecretReference
{
    public string Key { get; }

    public SecretReference(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        Key = key;
    }
}
