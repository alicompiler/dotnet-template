using System.Globalization;
using Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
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

        // The API binds and validates the Database configuration eagerly while the
        // builder is being set up (before WebApplication.Build), so overrides supplied
        // through ConfigureAppConfiguration would arrive too late. Environment variables
        // are read eagerly by WebApplication.CreateBuilder, so set them before the host
        // is first resolved below.
        var connectionString = new NpgsqlConnectionStringBuilder(_container.GetConnectionString());
        Environment.SetEnvironmentVariable("Database__Host", connectionString.Host);
        Environment.SetEnvironmentVariable("Database__Port", connectionString.Port.ToString(CultureInfo.InvariantCulture));
        Environment.SetEnvironmentVariable("Database__Username", connectionString.Username);
        Environment.SetEnvironmentVariable("Database__Password", connectionString.Password);
        Environment.SetEnvironmentVariable("Database__DatabaseName", connectionString.Database);

        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await context.Database.MigrateAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await _container.DisposeAsync();
        await DisposeAsync();
    }
}
