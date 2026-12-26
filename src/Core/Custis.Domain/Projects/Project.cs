namespace Custis.Domain.Projects;

public sealed class Project
{
    public ProjectId Id { get; }
    public string Name { get; }
    public IReadOnlyCollection<ProjectLocation> RegisteredLocations { get; }

    public Project(ProjectId id, string name, IEnumerable<ProjectLocation> registeredLocations)
    {
        if (id == default)
            throw new ArgumentException("A project ID is required.", nameof(id));

        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var locations = registeredLocations.Distinct().ToArray();
        if (locations.Length == 0 || locations.Contains(null))
            throw new ArgumentException("Provide at least one valid location.", nameof(registeredLocations));

        Id = id;
        Name = name.Trim();
        RegisteredLocations = Array.AsReadOnly(locations);
    }
}
