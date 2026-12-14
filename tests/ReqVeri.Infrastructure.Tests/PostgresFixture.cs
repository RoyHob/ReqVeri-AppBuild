using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using ReqVeri.Infrastructure.Data;

namespace ReqVeri.Infrastructure.Tests;

/// <summary>
/// A throwaway PostgreSQL database with the real migrations applied, and the same Identity setup as the web app.
/// Set REQVERI_TEST_POSTGRES to a server connection string (CI does); tests are skipped without it.
/// </summary>
public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly string? serverConnection = Environment.GetEnvironmentVariable("REQVERI_TEST_POSTGRES");
    private readonly string databaseName = $"reqveri_test_{Guid.NewGuid():N}";
    private ServiceProvider? services;

    public bool Available => serverConnection is not null;

    public IDbContextFactory<AppDbContext> Factory => services!.GetRequiredService<IDbContextFactory<AppDbContext>>();

    public AppDbContext CreateContext() => Factory.CreateDbContext();

    public IServiceScopeFactory Scopes => services!.GetRequiredService<IServiceScopeFactory>();

    public async Task InitializeAsync()
    {
        if (!Available)
        {
            return;
        }
        var connectionString = new NpgsqlConnectionStringBuilder(serverConnection) { Database = databaseName }.ConnectionString;

        var collection = new ServiceCollection();
        collection.AddLogging();
        collection.AddDbContextFactory<AppDbContext>(o => o.UseNpgsql(connectionString));
        collection.AddIdentityCore<ApplicationUser>(DependencyInjection.ConfigureIdentity)
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>();
        services = collection.BuildServiceProvider();

        await using var db = CreateContext();
        await db.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        if (services is null)
        {
            return;
        }
        await using (var db = CreateContext())
        {
            await db.Database.EnsureDeletedAsync();
        }
        await services.DisposeAsync();
    }
}

/// <summary>A fact that is skipped when no test PostgreSQL server is configured.</summary>
public sealed class PostgresFactAttribute : FactAttribute
{
    public PostgresFactAttribute()
    {
        if (Environment.GetEnvironmentVariable("REQVERI_TEST_POSTGRES") is null)
        {
            Skip = "Set REQVERI_TEST_POSTGRES to run database tests.";
        }
    }
}
