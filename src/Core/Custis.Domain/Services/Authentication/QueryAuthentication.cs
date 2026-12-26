namespace Custis.Domain.Services.Authentication;

public sealed record QueryAuthentication : AuthenticationDefinition
{
    public string ParameterName { get; }

    public QueryAuthentication(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        if (value.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not ('-' or '_')))
            throw new ArgumentException("Invalid ParameterName.", nameof(value));
        ParameterName = value;
    }
}
