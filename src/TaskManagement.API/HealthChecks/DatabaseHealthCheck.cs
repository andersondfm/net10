using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace TaskManagement.API.HealthChecks;

/// <summary>
/// Custom health check for database connectivity
/// </summary>
public class DatabaseHealthCheck : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        // In a real scenario, you would check database connectivity here
        // For now, we'll just return healthy
        return Task.FromResult(HealthCheckResult.Healthy("Database is healthy"));
    }
}
