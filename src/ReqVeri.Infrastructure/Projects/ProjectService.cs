using Microsoft.EntityFrameworkCore;
using ReqVeri.Application.Gates;
using ReqVeri.Application.Projects;
using ReqVeri.Domain.Brd;
using ReqVeri.Domain.Projects;
using ReqVeri.Infrastructure.Data;

namespace ReqVeri.Infrastructure.Projects;

/// <summary>
/// Projects and their BRD drafts. Every method checks ownership: a client reaches only their own projects,
/// an Admin can read every project but never change one.
/// Each call uses its own short-lived context: Blazor Server keeps scoped services for the whole circuit,
/// and a long-lived context would serve stale data.
/// </summary>
public sealed class ProjectService(IDbContextFactory<AppDbContext> dbFactory, TimeProvider clock) : IProjectService
{
    public async Task<IReadOnlyList<ProjectSummary>> ListAsync(CurrentUser user, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var query = db.Projects.AsNoTracking();
        if (!user.IsAdmin)
        {
            query = query.Where(p => p.OwnerId == user.Id);
        }

        var rows = await (
            from p in query
            join u in db.Users on p.OwnerId equals u.Id
            let v = p.Versions.OrderByDescending(x => x.Number).First()
            orderby p.UpdatedAt descending
            select new { p.Id, p.Name, u.Email, v.Number, v.State, p.UpdatedAt }).ToListAsync(ct);

        return rows.Select(r => new ProjectSummary(r.Id, r.Name, r.Email ?? "", r.Number, r.State, r.UpdatedAt)).ToList();
    }

    public async Task<Guid> CreateAsync(CurrentUser user, string name, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        if (user.IsAdmin)
        {
            throw new ProjectAccessDeniedException("Admins manage the platform; projects are created by clients.");
        }
        name = name.Trim();
        if (name.Length is 0 or > 200)
        {
            throw new ArgumentException("A project name must be 1 to 200 characters.", nameof(name));
        }

        var now = clock.GetUtcNow();
        var project = new ApplicationProject { Name = name, OwnerId = user.Id, CreatedAt = now, UpdatedAt = now };
        var document = BrdDocument.CreateFromTemplate();
        document.SetField(BrdTemplate.F.AppName, name);
        project.Versions.Add(new BrdVersion
        {
            ProjectId = project.Id,
            Number = 1,
            Document = document,
            CreatedAt = now,
            UpdatedAt = now,
        });

        db.Projects.Add(project);
        db.AuditEvents.Add(Audit(user, project.Id, "project.created", $"Created project \"{name}\" with BRD version 1."));
        await db.SaveChangesAsync(ct);
        return project.Id;
    }

    public async Task<ProjectView?> GetAsync(CurrentUser user, Guid projectId, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var project = await db.Projects.AsNoTracking().FirstOrDefaultAsync(p => p.Id == projectId, ct);
        if (project is null || !CanRead(user, project))
        {
            return null;
        }

        if (project.OwnerId != user.Id)
        {
            // Admin support access is read-only and every look is recorded.
            db.AuditEvents.Add(Audit(user, projectId, "admin.viewed", $"Admin opened project \"{project.Name}\" (read-only)."));
            await db.SaveChangesAsync(ct);
        }

        var version = await CurrentVersion(db, projectId, tracking: false, ct);
        var ownerEmail = await db.Users.Where(u => u.Id == project.OwnerId).Select(u => u.Email).FirstOrDefaultAsync(ct) ?? "";
        return new ProjectView(
            project.Id,
            project.Name,
            ownerEmail,
            version.Id,
            version.Number,
            version.State,
            version.Document,
            CanEdit(user, project, version),
            project.UpdatedAt);
    }

    public async Task SaveDocumentAsync(CurrentUser user, Guid projectId, BrdDocument document, string summary, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var project = await RequireOwnedProject(db, user, projectId, ct);
        var version = await CurrentVersion(db, projectId, tracking: true, ct);
        if (version.State != BrdVersionState.Draft)
        {
            throw new InvalidOperationException($"BRD version {version.Number} is {version.State} and cannot be edited.");
        }

        var changes = DocumentDiff.Describe(version.Document, document);
        if (changes.Count == 0)
        {
            return;
        }

        var now = clock.GetUtcNow();
        version.Document = document.Clone();
        version.GateResults = null;
        version.CheckedAt = null;
        version.UpdatedAt = now;
        project.UpdatedAt = now;

        var detail = $"{summary}: {changes.Count} change{(changes.Count == 1 ? "" : "s")}.\n" + string.Join("\n", changes.Take(50));
        if (changes.Count > 50)
        {
            detail += $"\n... and {changes.Count - 50} more.";
        }
        db.AuditEvents.Add(Audit(user, projectId, "brd.saved", detail));
        await db.SaveChangesAsync(ct);
    }

    public async Task RenameAsync(CurrentUser user, Guid projectId, string name, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var project = await RequireOwnedProject(db, user, projectId, ct);
        name = name.Trim();
        if (name.Length is 0 or > 200)
        {
            throw new ArgumentException("A project name must be 1 to 200 characters.", nameof(name));
        }
        if (name == project.Name)
        {
            return;
        }

        db.AuditEvents.Add(Audit(user, projectId, "project.renamed", $"Renamed \"{project.Name}\" to \"{name}\"."));
        project.Name = name;
        project.UpdatedAt = clock.GetUtcNow();
        await db.SaveChangesAsync(ct);
    }

    public async Task<CompletenessReport> RunCheckAsync(CurrentUser user, Guid projectId, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var project = await db.Projects.FirstOrDefaultAsync(p => p.Id == projectId, ct);
        if (project is null || !CanRead(user, project))
        {
            throw new ProjectAccessDeniedException("You do not have access to this project.");
        }

        var version = await CurrentVersion(db, projectId, tracking: true, ct);
        var context = new GateContext(version.SignedOffAt is not null, ReceivedAttachments: []);
        var report = CompletenessChecker.Check(version.Document, context);

        // Admins may look at a check but only the owner's run is stored.
        if (project.OwnerId == user.Id)
        {
            version.GateResults = report.Results
                .Select(r => new GateResultRecord { Number = r.Gate.Number, Status = r.Status.ToString(), Findings = [.. r.Findings] })
                .ToList();
            version.CheckedAt = clock.GetUtcNow();
            db.AuditEvents.Add(Audit(user, projectId, "brd.checked",
                $"Completeness check on version {version.Number}: {report.PassedCount} of {report.Results.Count} gates passed."));
            await db.SaveChangesAsync(ct);
        }
        return report;
    }

    public async Task<IReadOnlyList<AuditEvent>> AuditLogAsync(CurrentUser user, Guid? projectId, int take = 200, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        IQueryable<AuditEvent> query = db.AuditEvents.AsNoTracking();
        if (projectId is { } id)
        {
            var project = await db.Projects.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);
            if (project is null || !CanRead(user, project))
            {
                throw new ProjectAccessDeniedException("You do not have access to this project.");
            }
            query = query.Where(a => a.ProjectId == id);
        }
        else if (!user.IsAdmin)
        {
            throw new ProjectAccessDeniedException("Only Admins can read the platform audit log.");
        }

        return await query.OrderByDescending(a => a.At).ThenByDescending(a => a.Id).Take(take).ToListAsync(ct);
    }

    private static bool CanRead(CurrentUser user, ApplicationProject project) => user.IsAdmin || project.OwnerId == user.Id;

    private static bool CanEdit(CurrentUser user, ApplicationProject project, BrdVersion version) =>
        project.OwnerId == user.Id && version.State == BrdVersionState.Draft;

    private static async Task<ApplicationProject> RequireOwnedProject(AppDbContext db, CurrentUser user, Guid projectId, CancellationToken ct)
    {
        var project = await db.Projects.FirstOrDefaultAsync(p => p.Id == projectId, ct);
        if (project is null || project.OwnerId != user.Id)
        {
            throw new ProjectAccessDeniedException("Only the project's owner can change it.");
        }
        return project;
    }

    private static async Task<BrdVersion> CurrentVersion(AppDbContext db, Guid projectId, bool tracking, CancellationToken ct)
    {
        var query = tracking ? db.BrdVersions : db.BrdVersions.AsNoTracking();
        return await query.Where(v => v.ProjectId == projectId).OrderByDescending(v => v.Number).FirstAsync(ct);
    }

    private AuditEvent Audit(CurrentUser user, Guid? projectId, string action, string detail) => new()
    {
        At = clock.GetUtcNow(),
        ActorId = user.Id,
        ActorEmail = user.Email,
        ProjectId = projectId,
        Action = action,
        Detail = detail,
    };
}
