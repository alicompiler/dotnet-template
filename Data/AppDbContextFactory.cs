using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Data.Setup;

public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        // TODO: change the base path based on the api project you are using
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory() + "/../RestApi")
            .AddJsonFile("appsettings.json")
            .AddJsonFile($"appsettings.{env}.json", optional: true)
            .Build();

        var host = config.GetValue<string>("Database:Host");
        var port = config.GetValue<int>("Database:Port");
        var username = config.GetValue<string>("Database:Username");
        var password = config.GetValue<string>("Database:Password");
        var databaseName = config.GetValue<string>("Database:DatabaseName");
        var connectionString = $"Host={host};Port={port};Username={username};Password={password};Database={databaseName}";

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new AppDbContext(options);
    }
}
