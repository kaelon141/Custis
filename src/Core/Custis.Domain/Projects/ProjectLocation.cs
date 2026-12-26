namespace Custis.Domain.Projects;

public sealed record ProjectLocation
{
    public string Path { get; }

    public ProjectLocation(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        Path = path;
    }
}
