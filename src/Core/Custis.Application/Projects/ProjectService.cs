using Custis.Domain.Projects;

namespace Custis.Application.Projects;

public sealed class ProjectService(IProjectRepository repository, ProjectResolver resolver)
{
    public async Task<Project> RegisterAsync(string name, IEnumerable<string> directories, CancellationToken token = default)
    {
        var locations = directories.Select(path => new ProjectLocation(ProjectResolver.Canonicalize(path)));
        var project = new Project(ProjectId.New(), name, locations);
        var existing = await repository.ListAsync(token);
        if (existing.SelectMany(p => p.RegisteredLocations).Intersect(project.RegisteredLocations).Any())
            throw new InvalidOperationException("Location is already registered.");

        await repository.AddAsync(project, token);
        return project;
    }

    public async Task<Project?> ResolveAsync(string trustedDirectory, CancellationToken token = default) =>
        await resolver.ResolveAsync(trustedDirectory, await repository.ListAsync(token), token);
}
