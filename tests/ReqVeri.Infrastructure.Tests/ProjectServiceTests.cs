using Microsoft.EntityFrameworkCore;
using ReqVeri.Application.Gates;
using ReqVeri.Application.Projects;
using ReqVeri.Domain.Brd;
using ReqVeri.Domain.Projects;
using ReqVeri.Infrastructure.Data;
using ReqVeri.Infrastructure.Projects;

namespace ReqVeri.Infrastructure.Tests;

public class ProjectServiceTests(PostgresFixture pg) : IClassFixture<PostgresFixture>
{
    private async Task<CurrentUser> NewUserAsync(bool admin = false)
    {
        var email = $"{Guid.NewGuid():N}@example.test";
        await using var db = pg.CreateContext();
        var user = new ApplicationUser { UserName = email, Email = email, NormalizedEmail = email.ToUpperInvariant(), NormalizedUserName = email.ToUpperInvariant() };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return new CurrentUser(user.Id, email, admin);
    }

    private ProjectService Service() => new(pg.Factory, TimeProvider.System);

    [PostgresFact]
    public async Task Client_creates_a_project_with_a_draft_version_1_from_the_template()
    {
        var client = await NewUserAsync();
        var svc = Service();

        var id = await svc.CreateAsync(client, "  Branch ordering  ");
        var view = await svc.GetAsync(client, id);

        Assert.NotNull(view);
        Assert.Equal("Branch ordering", view.Name);
        Assert.Equal(1, view.VersionNumber);
        Assert.Equal(BrdVersionState.Draft, view.State);
        Assert.True(view.CanEdit);
        Assert.Equal("Branch ordering", view.Document.GetField(BrdTemplate.F.AppName));
        Assert.Equal(3, view.Document.Rows(BrdTemplate.T.Roles).Count);
    }

    [PostgresFact]
    public async Task A_client_cannot_see_or_change_another_clients_project()
    {
        var owner = await NewUserAsync();
        var other = await NewUserAsync();
        var svc = Service();
        var id = await svc.CreateAsync(owner, "Private app");

        Assert.Null(await svc.GetAsync(other, id));
        Assert.DoesNotContain(await svc.ListAsync(other), p => p.Id == id);
        await Assert.ThrowsAsync<ProjectAccessDeniedException>(() => svc.SaveDocumentAsync(other, id, new BrdDocument(), "x"));
        await Assert.ThrowsAsync<ProjectAccessDeniedException>(() => svc.RenameAsync(other, id, "Mine now"));
        await Assert.ThrowsAsync<ProjectAccessDeniedException>(() => svc.RunCheckAsync(other, id));
        await Assert.ThrowsAsync<ProjectAccessDeniedException>(() => svc.AuditLogAsync(other, id));
    }

    [PostgresFact]
    public async Task Admin_reads_every_project_read_only_and_each_view_is_logged()
    {
        var owner = await NewUserAsync();
        var admin = await NewUserAsync(admin: true);
        var svc = Service();
        var id = await svc.CreateAsync(owner, "Client app");

        var view = await svc.GetAsync(admin, id);

        Assert.NotNull(view);
        Assert.False(view.CanEdit);
        Assert.Contains(await svc.ListAsync(admin), p => p.Id == id);
        await Assert.ThrowsAsync<ProjectAccessDeniedException>(() => svc.SaveDocumentAsync(admin, id, view.Document, "x"));
        await Assert.ThrowsAsync<ProjectAccessDeniedException>(() => svc.CreateAsync(admin, "Admin app"));

        var log = await svc.AuditLogAsync(owner, id);
        Assert.Contains(log, e => e.Action == "admin.viewed" && e.ActorId == admin.Id);
    }

    [PostgresFact]
    public async Task Saving_stores_the_answers_records_the_changes_and_clears_old_check_results()
    {
        var client = await NewUserAsync();
        var svc = Service();
        var id = await svc.CreateAsync(client, "App");
        await svc.RunCheckAsync(client, id);

        var doc = (await svc.GetAsync(client, id))!.Document;
        doc.SetField(BrdTemplate.F.Deadline, "June 2027");
        doc.AddRow(BrdTemplate.T.Requirements).Set(BrdTemplate.C.Requirement, "Customers place orders");
        await svc.SaveDocumentAsync(client, id, doc, "Section 1 saved");

        await using var fresh = pg.CreateContext();
        var version = await fresh.BrdVersions.SingleAsync(v => v.ProjectId == id);
        Assert.Equal("June 2027", version.Document.GetField(BrdTemplate.F.Deadline));
        Assert.Equal("BR1", version.Document.Rows(BrdTemplate.T.Requirements).Single().Id);
        Assert.Null(version.GateResults);

        var saved = await fresh.AuditEvents.Where(a => a.ProjectId == id && a.Action == "brd.saved").SingleAsync();
        Assert.Contains("Deadline: \"\" -> \"June 2027\"", saved.Detail);
        Assert.Contains("added row BR1", saved.Detail);
    }

    [PostgresFact]
    public async Task Saving_without_changes_writes_nothing()
    {
        var client = await NewUserAsync();
        var svc = Service();
        var id = await svc.CreateAsync(client, "App");

        var doc = (await svc.GetAsync(client, id))!.Document;
        await svc.SaveDocumentAsync(client, id, doc, "Section 1 saved");

        Assert.DoesNotContain(await svc.AuditLogAsync(client, id), e => e.Action == "brd.saved");
    }

    [PostgresFact]
    public async Task A_version_that_is_no_longer_a_draft_cannot_be_edited()
    {
        var client = await NewUserAsync();
        var svc = Service();
        var id = await svc.CreateAsync(client, "App");

        await using (var direct = pg.CreateContext())
        {
            var version = await direct.BrdVersions.SingleAsync(v => v.ProjectId == id);
            version.State = BrdVersionState.Approved;
            await direct.SaveChangesAsync();
        }

        var view = await svc.GetAsync(client, id);
        Assert.False(view!.CanEdit);
        view.Document.SetField(BrdTemplate.F.Deadline, "Later");
        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.SaveDocumentAsync(client, id, view.Document, "x"));
    }

    [PostgresFact]
    public async Task Running_the_check_stores_all_22_results_for_the_owner()
    {
        var client = await NewUserAsync();
        var svc = Service();
        var id = await svc.CreateAsync(client, "App");

        var report = await svc.RunCheckAsync(client, id);

        Assert.Equal(22, report.Results.Count);
        Assert.False(report.AllPassed);
        Assert.Equal(GateStatus.Failed, report.Results.Single(r => r.Gate.Number == 22).Status);

        await using var fresh = pg.CreateContext();
        var version = await fresh.BrdVersions.SingleAsync(v => v.ProjectId == id);
        Assert.Equal(22, version.GateResults!.Count);
        Assert.NotNull(version.CheckedAt);
    }

    [PostgresFact]
    public async Task Only_admins_read_the_platform_audit_log()
    {
        var client = await NewUserAsync();
        var admin = await NewUserAsync(admin: true);
        var svc = Service();
        await svc.CreateAsync(client, "App");

        await Assert.ThrowsAsync<ProjectAccessDeniedException>(() => svc.AuditLogAsync(client, null));
        Assert.NotEmpty(await svc.AuditLogAsync(admin, null));
    }
}
