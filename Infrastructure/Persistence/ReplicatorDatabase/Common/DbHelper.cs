using Microsoft.Extensions.Configuration;

namespace ReplicatorDatabase.Common;

public class DbHelper
{
    public static string GetReplicatorConnectionString(IConfiguration configuration)
    {
        // Read environment variables from configuration
        var host = configuration["AMS_R_HOST"];
        var port = configuration["AMS_R_PORT"];
        var database = configuration["AMS_R_NAME"];
        var userId = configuration["AMS_R_USER"];
        var password = configuration["AMS_R_PASS"];

        // Validate that all required variables are present
        if (string.IsNullOrEmpty(host) || string.IsNullOrEmpty(port) || 
            string.IsNullOrEmpty(database) || string.IsNullOrEmpty(userId) || 
            string.IsNullOrEmpty(password))
        {
            throw new InvalidOperationException("Одна или несколько переменных окружения для соединения с БД не установлены.");
        }

        // Construct and return the connection string
        return $"Host={host};Port={port};Database={database};User Id={userId};Password={password}";
    }
}