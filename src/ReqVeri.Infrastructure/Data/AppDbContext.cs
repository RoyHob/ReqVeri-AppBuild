using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ReqVeri.Domain.Brd;
using ReqVeri.Domain.Projects;

namespace ReqVeri.Infrastructure.Data;

public class ApplicationUser : IdentityUser
{
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public DbSet<ApplicationProject> Projects => Set<ApplicationProject>();

    public DbSet<BrdVersion> BrdVersions => Set<BrdVersion>();

    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationProject>(e =>
        {
            e.ToTable("projects");
            e.Property(p => p.Name).HasMaxLength(200).IsRequired();
            e.Property(p => p.OwnerId).IsRequired();
            e.HasIndex(p => p.OwnerId);
            e.HasOne<ApplicationUser>().WithMany().HasForeignKey(p => p.OwnerId).OnDelete(DeleteBehavior.Restrict);
            e.HasMany(p => p.Versions).WithOne().HasForeignKey(v => v.ProjectId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<BrdVersion>(e =>
        {
            e.ToTable("brd_versions");
            e.HasIndex(v => new { v.ProjectId, v.Number }).IsUnique();
            e.Property(v => v.State).HasConversion<string>().HasMaxLength(20);
            e.Property(v => v.Document).HasConversion(JsonConverter<BrdDocument>(), JsonComparer<BrdDocument>()).HasColumnType("jsonb");
            e.Property(v => v.GateResults).HasConversion(JsonConverter<List<GateResultRecord>?>(), JsonComparer<List<GateResultRecord>?>()).HasColumnType("jsonb");
        });

        builder.Entity<AuditEvent>(e =>
        {
            e.ToTable("audit_events");
            e.HasIndex(a => a.ProjectId);
            e.HasIndex(a => a.At);
            e.Property(a => a.Action).HasMaxLength(100);
        });
    }

    private static ValueConverter<T, string> JsonConverter<T>() =>
        new(v => JsonSerializer.Serialize(v, Json), v => JsonSerializer.Deserialize<T>(v, Json)!);

    private static ValueComparer<T> JsonComparer<T>() =>
        new(
            (a, b) => JsonSerializer.Serialize(a, Json) == JsonSerializer.Serialize(b, Json),
            v => JsonSerializer.Serialize(v, Json).GetHashCode(),
            v => JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(v, Json), Json)!);
}
