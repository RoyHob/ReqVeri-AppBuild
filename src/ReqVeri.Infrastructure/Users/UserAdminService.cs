using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ReqVeri.Application.Projects;
using ReqVeri.Application.Users;
using ReqVeri.Domain.Projects;
using ReqVeri.Infrastructure.Data;

namespace ReqVeri.Infrastructure.Users;

/// <summary>
/// Uses a fresh scope per call so Identity and EF never work on data cached for the whole Blazor circuit.
/// </summary>
public sealed class UserAdminService(IServiceScopeFactory scopes, TimeProvider clock) : IUserAdminService
{
    public async Task<IReadOnlyList<UserSummary>> ListAsync(CurrentUser admin, CancellationToken ct = default)
    {
        RequireAdmin(admin);
        using var scope = scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var now = clock.GetUtcNow();

        var adminRoleId = await db.Roles.Where(r => r.Name == Roles.Admin).Select(r => r.Id).FirstOrDefaultAsync(ct);
        var adminIds = await db.UserRoles.Where(ur => ur.RoleId == adminRoleId).Select(ur => ur.UserId).ToListAsync(ct);
        var projectCounts = await db.Projects.GroupBy(p => p.OwnerId).Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count, ct);

        var all = await db.Users.AsNoTracking().OrderBy(u => u.Email).ToListAsync(ct);
        return all.Select(u => new UserSummary(
                u.Id,
                u.Email ?? "",
                adminIds.Contains(u.Id) ? Roles.Admin : Roles.Client,
                u.EmailConfirmed,
                u.LockoutEnd is null || u.LockoutEnd <= now,
                projectCounts.GetValueOrDefault(u.Id),
                u.CreatedAt))
            .ToList();
    }

    public async Task DeactivateAsync(CurrentUser admin, string userId, CancellationToken ct = default)
    {
        RequireAdmin(admin);
        if (userId == admin.Id)
        {
            throw new InvalidOperationException("You cannot deactivate your own account.");
        }

        using var scope = scopes.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await users.FindByIdAsync(userId) ?? throw new KeyNotFoundException("User not found.");
        await users.SetLockoutEnabledAsync(user, true);
        await users.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
        // Ends existing sessions at their next security-stamp check.
        await users.UpdateSecurityStampAsync(user);
        await AuditAsync(scope, admin, "user.deactivated", $"Deactivated {user.Email}.", ct);
    }

    public async Task ReactivateAsync(CurrentUser admin, string userId, CancellationToken ct = default)
    {
        RequireAdmin(admin);
        using var scope = scopes.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await users.FindByIdAsync(userId) ?? throw new KeyNotFoundException("User not found.");
        await users.SetLockoutEndDateAsync(user, null);
        await users.ResetAccessFailedCountAsync(user);
        await AuditAsync(scope, admin, "user.reactivated", $"Reactivated {user.Email}.", ct);
    }

    private async Task AuditAsync(IServiceScope scope, CurrentUser admin, string action, string detail, CancellationToken ct)
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.AuditEvents.Add(new AuditEvent
        {
            At = clock.GetUtcNow(),
            ActorId = admin.Id,
            ActorEmail = admin.Email,
            Action = action,
            Detail = detail,
        });
        await db.SaveChangesAsync(ct);
    }

    private static void RequireAdmin(CurrentUser user)
    {
        if (!user.IsAdmin)
        {
            throw new ProjectAccessDeniedException("Only Admins can manage users.");
        }
    }
}
