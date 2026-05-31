using System.Globalization;
using Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Testcontainers.PostgreSql;

namespace GraphqlApi.Tests;

/// <summary>
/// Boots the GraphQL API in-memory against a disposable PostgreSQL container,
/// overriding the database configuration to point at the container.
/// </summary>
public sealed class PostgresApiFactory : WebApplicationFactory<ApiMarker>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:18-alpine").Build();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await context.Database.MigrateAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        var connectionString = new NpgsqlConnectionStringBuilder(_container.GetConnectionString());
        builder.ConfigureAppConfiguration(config => config.AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                ["Database:Host"] = connectionString.Host,
                ["Database:Port"] = connectionString.Port.ToString(CultureInfo.InvariantCulture),
                ["Database:Username"] = connectionString.Username,
                ["Database:Password"] = connectionString.Password,
                ["Database:DatabaseName"] = connectionString.Database,
            }));
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await _container.DisposeAsync();
        await DisposeAsync();
    }
}
