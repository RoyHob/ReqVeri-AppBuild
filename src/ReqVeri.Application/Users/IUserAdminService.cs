using ReqVeri.Application.Projects;

namespace ReqVeri.Application.Users;

public sealed record UserSummary(string Id, string Email, string Role, bool EmailConfirmed, bool Active, int ProjectCount, DateTimeOffset CreatedAt);

/// <summary>Admin-only user management. Every call checks that the caller is an Admin and writes an audit event.</summary>
public interface IUserAdminService
{
    Task<IReadOnlyList<UserSummary>> ListAsync(CurrentUser admin, CancellationToken ct = default);

    /// <summary>Blocks sign-in. The user's projects and history are kept.</summary>
    Task DeactivateAsync(CurrentUser admin, string userId, CancellationToken ct = default);

    Task ReactivateAsync(CurrentUser admin, string userId, CancellationToken ct = default);
}
