using Data;
using Data.Products;
using Domain.Products;
using Microsoft.EntityFrameworkCore;

namespace GraphqlApi.Setup;

public static class DatabaseSetup
{
    public static WebApplicationBuilder AddDatabase(this WebApplicationBuilder builder)
    {
        var dbConfig = DatabaseConfig.FromConfiguration(builder.Configuration);
        builder.Services.Configure<DatabaseConfig>(builder.Configuration.GetSection(DatabaseConfig.SectionName));

        builder.Services.AddDbContext<AppDbContext>((options) =>
            options
                .UseNpgsql(
                    dbConfig.GetConnectionString(),
                    npgsql => npgsql.EnableRetryOnFailure()
                )
        );

        RegisterRepositories(builder.Services);

        return builder;
    }

    private static void RegisterRepositories(IServiceCollection services)
    {
        services.AddScoped<IProductRepository, ProductRepository>();
    }
}
