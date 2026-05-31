using Shared.Exception;

namespace GraphqlApi.Setup;

public class DatabaseConfig
{
    public required string Host { get; set; }
    public required string DatabaseName { get; set; }
    public required string Username { get; set; }
    public required string Password { get; set; }
    public required int Port { get; set; }

    public void ThrowIfInvalid()
    {
        if (string.IsNullOrWhiteSpace(Host))
        {
            throw new ConfigurationException("Host is required.");
        }

        if (string.IsNullOrWhiteSpace(DatabaseName))
        {
            throw new ConfigurationException("DatabaseName is required.");
        }

        if (string.IsNullOrWhiteSpace(Username))
        {
            throw new ConfigurationException("Username is required.");
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            throw new ConfigurationException("Password is required.");
        }

        if (Port <= 0)
        {
            throw new ConfigurationException("Port must be a positive integer.");
        }
    }

    public string GetConnectionString()
    {
        return $"Host={Host};Port={Port};Username={Username};Password={Password};Database={DatabaseName}";
    }

    public static DatabaseConfig FromConfiguration(IConfiguration configuration)
    {
        var dbConfig = configuration.GetSection("Database").Get<DatabaseConfig>();
        if (dbConfig is null)
        {
            throw new ConfigurationException("Database configuration section is missing or invalid.");
        }

        dbConfig.ThrowIfInvalid();
        return dbConfig;
    }
}
