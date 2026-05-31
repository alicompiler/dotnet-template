using Data;
using Microsoft.EntityFrameworkCore;

namespace GraphqlApi.Setup;

public static class DatabaseSetup
{
    public static void AddDatabase(this WebApplicationBuilder builder)
    {
        var dbConfig = DatabaseConfig.FromConfiguration(builder.Configuration);
        var connectionString = dbConfig.GetConnectionString();

        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString)
        );

        RegisterRepositories(builder);
    }

    private static void RegisterRepositories(WebApplicationBuilder builder)
    {
        builder.ToString();
        // TODO: configure your repositories here
    }
}
