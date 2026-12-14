using ReqVeri.Application.Gates;
using ReqVeri.Domain.Brd;
using ReqVeri.Domain.Projects;

namespace ReqVeri.Application.Projects;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Client = "Client";
}

/// <summary>The signed-in person, as the services see them.</summary>
public sealed record CurrentUser(string Id, string Email, bool IsAdmin);

public sealed record ProjectSummary(Guid Id, string Name, string OwnerEmail, int VersionNumber, BrdVersionState State, DateTimeOffset UpdatedAt);

/// <param name="CanEdit">True only for the project's owner while the current version is a draft.</param>
public sealed record ProjectView(
    Guid Id,
    string Name,
    string OwnerEmail,
    Guid VersionId,
    int VersionNumber,
    BrdVersionState State,
    BrdDocument Document,
    bool CanEdit,
    DateTimeOffset UpdatedAt);

/// <summary>Thrown when a user asks for a project they may not see or change.</summary>
public sealed class ProjectAccessDeniedException(string message) : Exception(message);

public interface IProjectService
{
    /// <summary>Clients see their own projects; Admins see every project.</summary>
    Task<IReadOnlyList<ProjectSummary>> ListAsync(CurrentUser user, CancellationToken ct = default);

    /// <summary>Only clients create projects. The new project starts with BRD version 1 as a draft.</summary>
    Task<Guid> CreateAsync(CurrentUser user, string name, CancellationToken ct = default);

    /// <summary>Returns null when the project does not exist or the user may not see it.</summary>
    Task<ProjectView?> GetAsync(CurrentUser user, Guid projectId, CancellationToken ct = default);

    /// <summary>Saves the current draft. Only the owner may save. Clears earlier check results.</summary>
    Task SaveDocumentAsync(CurrentUser user, Guid projectId, BrdDocument document, string summary, CancellationToken ct = default);

    Task RenameAsync(CurrentUser user, Guid projectId, string name, CancellationToken ct = default);

    /// <summary>Runs the completeness gates on the current version and stores the result.</summary>
    Task<CompletenessReport> RunCheckAsync(CurrentUser user, Guid projectId, CancellationToken ct = default);

    Task<IReadOnlyList<AuditEvent>> AuditLogAsync(CurrentUser user, Guid? projectId, int take = 200, CancellationToken ct = default);
}
