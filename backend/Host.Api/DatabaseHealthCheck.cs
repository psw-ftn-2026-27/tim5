using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;

namespace Host.Api;

// Reports whether the backend can reach the database. Every module uses the same database, so
// one connection check covers them all. The response carries only the status, never the error.
public sealed class DatabaseHealthCheck : IHealthCheck
{
    private readonly string _connectionString;

    public DatabaseHealthCheck(IConfiguration configuration)
    {
        // Short connect and command timeouts (in seconds), so a hanging database gives Unhealthy
        // instead of a hanging health check.
        _connectionString = new NpgsqlConnectionStringBuilder(configuration.GetConnectionString("Database"))
        {
            Timeout = 3,
            CommandTimeout = 3
        }.ConnectionString;
    }

    // IHealthCheck forces the token into the signature; it is accepted and ignored.
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync();
            await using var command = new NpgsqlCommand("SELECT 1", connection);
            await command.ExecuteScalarAsync();
            return HealthCheckResult.Healthy();
        }
        catch (Exception)
        {
            return HealthCheckResult.Unhealthy();
        }
    }
}
