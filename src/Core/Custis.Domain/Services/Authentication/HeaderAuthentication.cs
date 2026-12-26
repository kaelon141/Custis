namespace Custis.Domain.Services.Authentication;

public sealed record HeaderAuthentication : AuthenticationDefinition
{
    public string HeaderName { get; }

    public HeaderAuthentication(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        if (value.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not ('-' or '_')))
            throw new ArgumentException("Invalid HeaderName.", nameof(value));
        HeaderName = value;
    }
}
