using Microsoft.EntityFrameworkCore;
using ReqVeri.Application.Projects;
using ReqVeri.Infrastructure.Data;
using ReqVeri.Infrastructure.Users;

namespace ReqVeri.Infrastructure.Tests;

public class UserAdminServiceTests(PostgresFixture pg) : IClassFixture<PostgresFixture>
{
    private async Task<CurrentUser> NewUserAsync(bool admin = false)
    {
        var email = $"{Guid.NewGuid():N}@example.test";
        await using var db = pg.CreateContext();
        var user = new ApplicationUser { UserName = email, Email = email, NormalizedEmail = email.ToUpperInvariant(), NormalizedUserName = email.ToUpperInvariant(), SecurityStamp = Guid.NewGuid().ToString() };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return new CurrentUser(user.Id, email, admin);
    }

    [PostgresFact]
    public async Task Admin_deactivates_and_reactivates_a_client_and_both_are_audited()
    {
        var admin = await NewUserAsync(admin: true);
        var client = await NewUserAsync();
        var svc = new UserAdminService(pg.Scopes, TimeProvider.System);

        await svc.DeactivateAsync(admin, client.Id);
        Assert.False((await svc.ListAsync(admin)).Single(u => u.Id == client.Id).Active);

        await svc.ReactivateAsync(admin, client.Id);
        Assert.True((await svc.ListAsync(admin)).Single(u => u.Id == client.Id).Active);

        await using var db = pg.CreateContext();
        var actions = await db.AuditEvents.Where(a => a.ActorId == admin.Id).Select(a => a.Action).ToListAsync();
        Assert.Contains("user.deactivated", actions);
        Assert.Contains("user.reactivated", actions);
    }

    [PostgresFact]
    public async Task Clients_cannot_manage_users_and_admins_cannot_deactivate_themselves()
    {
        var admin = await NewUserAsync(admin: true);
        var client = await NewUserAsync();
        var svc = new UserAdminService(pg.Scopes, TimeProvider.System);

        await Assert.ThrowsAsync<ProjectAccessDeniedException>(() => svc.ListAsync(client));
        await Assert.ThrowsAsync<ProjectAccessDeniedException>(() => svc.DeactivateAsync(client, admin.Id));
        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.DeactivateAsync(admin, admin.Id));
    }
}
