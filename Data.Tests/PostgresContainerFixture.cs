using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace Data.Tests;

/// <summary>
/// Spins up a disposable PostgreSQL container once per test collection and
/// applies the EF Core migrations so tests run against a real database.
/// </summary>
public sealed class PostgresContainerFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:18-alpine")
        .Build();

    public string ConnectionString => _container.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        await using var context = CreateContext();
        await context.Database.MigrateAsync();
    }

    public AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(ConnectionString)
            .Options;

        return new AppDbContext(options);
    }

    public async Task DisposeAsync()
    {
        await _container.DisposeAsync();
    }
}

[CollectionDefinition(nameof(PostgresCollectionDefinition))]
public sealed class PostgresCollectionDefinition : ICollectionFixture<PostgresContainerFixture>;
