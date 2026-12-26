namespace Vairas.UserManagement.Configuration;

public static class HealthChecksConfiguration
{
    private const string DatabaseCheckName = "database";
    private const string ReadyTag = "ready";

    public static IServiceCollection AddServiceHealthChecks(this IServiceCollection services)
    {
        services
            .AddHealthChecks()
            .AddDbContextCheck<VairasDbContext>(
                DatabaseCheckName,
                tags: [ReadyTag],
                customTestQuery: CanReadEveryTableAsync
            );
        return services;
    }

    /// <summary>
    /// Ready means the migrations are applied and the service may read its tables, not only that a connection
    /// opens. The results are not used: a missing table or a lost grant makes the query throw.
    /// </summary>
    private static async Task<bool> CanReadEveryTableAsync(VairasDbContext db, CancellationToken ct)
    {
        await db.Users.AnyAsync(ct);
        await db.Students.AnyAsync(ct);
        await db.Teachers.AnyAsync(ct);
        await db.Administrators.AnyAsync(ct);
        await db.Operations.AnyAsync(ct);
        await db.Outbox.AnyAsync(ct);
        return true;
    }

    public static WebApplication MapServiceHealthChecks(this WebApplication app)
    {
        app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
        app.MapHealthChecks(
            "/health/ready",
            new HealthCheckOptions { Predicate = check => check.Tags.Contains(ReadyTag) }
        );
        return app;
    }
}
