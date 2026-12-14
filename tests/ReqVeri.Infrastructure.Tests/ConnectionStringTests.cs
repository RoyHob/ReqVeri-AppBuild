using Microsoft.Extensions.Configuration;
using Npgsql;

namespace ReqVeri.Infrastructure.Tests;

public class ConnectionStringTests
{
    [Fact]
    public void Database_url_is_converted_to_an_npgsql_connection_string()
    {
        var cs = new NpgsqlConnectionStringBuilder(
            DependencyInjection.FromDatabaseUrl("postgresql://reqveri:p%40ss@dpg-abc.internal:6543/reqveri_db"));

        Assert.Equal("dpg-abc.internal", cs.Host);
        Assert.Equal(6543, cs.Port);
        Assert.Equal("reqveri_db", cs.Database);
        Assert.Equal("reqveri", cs.Username);
        Assert.Equal("p@ss", cs.Password);
    }

    [Fact]
    public void Database_url_without_a_port_uses_5432()
    {
        var cs = new NpgsqlConnectionStringBuilder(DependencyInjection.FromDatabaseUrl("postgres://u:p@host/db"));
        Assert.Equal(5432, cs.Port);
    }

    [Fact]
    public void Database_url_wins_over_the_configured_connection_string()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = "Host=local;Database=a",
            ["DATABASE_URL"] = "postgres://u:p@remote:5432/b",
        }).Build();

        Assert.Equal("remote", new NpgsqlConnectionStringBuilder(DependencyInjection.ResolveConnectionString(config)).Host);
    }
}
