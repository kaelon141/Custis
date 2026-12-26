namespace Custis.Domain.Services.Authentication;

public sealed record BasicAuthentication : AuthenticationDefinition
{
    public string Username { get; }

    public BasicAuthentication(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        if (value.Contains(':') || value.Any(char.IsControl))
            throw new ArgumentException("Invalid Username.", nameof(value));
        Username = value;
    }
}
