using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Orders.Api.Infrastructure.Persistence;

namespace Orders.Api.Infrastructure.HealthChecks;

public sealed class DatabaseHealthCheck : IHealthCheck
{
    private readonly OrdersDbContext _context;

    public DatabaseHealthCheck(
        OrdersDbContext context)
    {
        _context = context;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var canConnect = await _context.Database
            .CanConnectAsync(cancellationToken);

        return canConnect
            ? HealthCheckResult.Healthy(
                "Orders database is available.")
            : HealthCheckResult.Unhealthy(
                "Orders database is unavailable.");
    }
}