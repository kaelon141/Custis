using Custis.Domain.Projects;

namespace Custis.Application.Projects;

public interface IProjectRepository
{
    Task<IReadOnlyList<Project>> ListAsync(CancellationToken token);
    // Implementations must reject conflicting canonical locations atomically.
    Task AddAsync(Project project, CancellationToken token);
}
