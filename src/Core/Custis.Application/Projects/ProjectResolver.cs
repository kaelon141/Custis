using System.Diagnostics;
using Custis.Domain.Projects;

namespace Custis.Application.Projects;

/// <summary>Call only with a directory established by the trusted host. A match does not authenticate a caller.</summary>
public sealed class ProjectResolver
{
    public async Task<Project?> ResolveAsync(string trustedDirectory, IEnumerable<Project> projects,
        CancellationToken cancellationToken = default)
    {
        var directory = Canonicalize(trustedDirectory);
        var registrations = projects.SelectMany(project => project.RegisteredLocations
            .Select(location => (Root: Canonicalize(location.Path), Project: project))).ToArray();

        // Walk ancestors so a nested registration wins and sibling prefixes never match.
        for (var current = new DirectoryInfo(directory); current != null; current = current.Parent)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var matches = registrations.Where(r => r.Root == current.FullName)
                .Select(r => r.Project).DistinctBy(p => p.Id).ToArray();
            if (matches.Length > 0)
                return matches.Length == 1 ? matches[0] : null;
        }

        // Only a registered repository root can confer access to another worktree.
        // Never trust a .git pointer in the candidate checkout alone.
        var candidates = new Dictionary<ProjectId, Project>();
        foreach (var (root, project) in registrations)
        {
            if (!HasGitMarker(root))
                continue;

            var listing = await GitAsync(root, cancellationToken, "worktree", "list", "--porcelain", "-z");
            if (listing is null)
                return null;

            var roots = listing.Split('\0').Where(line => line.StartsWith("worktree ", StringComparison.Ordinal))
                .Select(line => line["worktree ".Length..]).ToHashSet(StringComparer.Ordinal);
            if (!roots.Contains(root))
                continue;

            for (var current = new DirectoryInfo(directory); current != null; current = current.Parent)
            {
                if (!HasGitMarker(current.FullName))
                    continue;

                if (roots.Contains(current.FullName) &&
                    await CommonDirectoryAsync(root, cancellationToken) is { } common &&
                    common == await CommonDirectoryAsync(current.FullName, cancellationToken))
                    candidates[project.Id] = project;
                break;
            }
        }

        return candidates.Count == 1 ? candidates.Values.Single() : null;
    }

    internal static string Canonicalize(string path)
    {
        if (!Path.IsPathFullyQualified(path))
            throw new ArgumentException("Expected an absolute directory.", nameof(path));

        var root = Path.GetPathRoot(path)!;
        var current = root;
        foreach (var part in path[root.Length..].Split([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar],
                     StringSplitOptions.RemoveEmptyEntries))
        {
            var directory = new DirectoryInfo(Path.Combine(current, part));
            if (!directory.Exists)
                throw new DirectoryNotFoundException(directory.FullName);

            current = directory.ResolveLinkTarget(true)?.FullName ?? directory.FullName;
        }

        return Path.TrimEndingDirectorySeparator(current);
    }

    private static bool HasGitMarker(string root) => Path.Exists(Path.Combine(root, ".git"));

    private static async Task<string?> CommonDirectoryAsync(string root, CancellationToken token)
    {
        var result = await GitAsync(root, token, "rev-parse", "--path-format=absolute", "--git-common-dir");
        return result is null ? null : Canonicalize(result.TrimEnd('\r', '\n'));
    }

    private static async Task<string?> GitAsync(string root, CancellationToken token, params string[] arguments)
    {
        var start = new ProcessStartInfo("git")
        {
            WorkingDirectory = root,
            RedirectStandardOutput = true,
            UseShellExecute = false
        };
        foreach (var key in start.Environment.Keys.Where(k => k.StartsWith("GIT_", StringComparison.OrdinalIgnoreCase)).ToArray())
            start.Environment.Remove(key);
        foreach (var argument in arguments)
            start.ArgumentList.Add(argument);

        using var process = Process.Start(start)!;
        using var registration = token.Register(() => process.Kill());
        var output = await process.StandardOutput.ReadToEndAsync(token);
        await process.WaitForExitAsync(token);
        return process.ExitCode == 0 ? output : null;
    }
}
