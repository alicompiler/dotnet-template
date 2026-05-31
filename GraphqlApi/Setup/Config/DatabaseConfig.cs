using GraphqlApi.Exceptions;

namespace GraphqlApi.Setup;

public class DatabaseConfig
{
    public const string SectionName = "Database";

    public required string Host { get; set; }

    public required string DatabaseName { get; set; }

    public required string Username { get; set; }

    public required string Password { get; set; }

    public required int Port { get; set; }

    private void ThrowIfInvalid()
    {
        if (string.IsNullOrWhiteSpace(Host))
        {
            throw new ConfigurationException("Database:Host is required.");
        }

        if (string.IsNullOrWhiteSpace(DatabaseName))
        {
            throw new ConfigurationException("Database:DatabaseName is required.");
        }

        if (string.IsNullOrWhiteSpace(Username))
        {
            throw new ConfigurationException("Database:Username is required.");
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            throw new ConfigurationException("Database:Password is required.");
        }

        if (Port <= 0)
        {
            throw new ConfigurationException("Database:Port must be a positive integer.");
        }
    }

    public string GetConnectionString()
    {
        return $"Host={Host};Port={Port};Username={Username};Password={Password};Database={DatabaseName}";
    }

    public static DatabaseConfig FromConfiguration(IConfiguration configuration)
    {
        var dbConfig = configuration.GetSection(SectionName).Get<DatabaseConfig>();
        if (dbConfig is null)
        {
            throw new ConfigurationException("Database configuration section is missing or invalid.");
        }

        dbConfig.ThrowIfInvalid();
        return dbConfig;
    }
}
