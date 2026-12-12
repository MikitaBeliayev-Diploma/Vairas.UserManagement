using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Vairas.UserManagement.Persistence.DataAccess;

namespace Vairas.UserManagement.HealthChecks;

/// <summary>
/// Readiness of the database as this service needs it: the connection uses the restricted runtime role and that role
/// can read every table the service owns. It does not look at the data.
/// </summary>
public sealed class DatabaseHealthCheck(IServiceScopeFactory scopes) : IHealthCheck
{
    private const string NotReady = "Database is not ready.";

    /// <summary>True when the current role cannot administer the database: no superuser or creation rights, no owned tables.</summary>
    private const string RestrictedRoleSql = """
        SELECT (NOT r.rolsuper AND NOT r.rolbypassrls AND NOT r.rolcreatedb
          AND NOT r.rolcreaterole AND NOT r.rolreplication
          AND NOT has_schema_privilege('public','CREATE')
          AND NOT has_database_privilege(current_database(),'CREATE')
          AND NOT has_database_privilege(current_database(),'TEMP')
          AND NOT EXISTS (SELECT 1 FROM pg_tables WHERE schemaname='public'
                          AND pg_has_role(current_user,tableowner,'MEMBER'))) AS "Value"
        FROM pg_roles r WHERE r.rolname=current_user
        """;

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            using var scope = scopes.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<VairasDbContext>();
            if (!await IsRestrictedRoleAsync(db, cancellationToken))
            {
                return HealthCheckResult.Unhealthy(NotReady);
            }

            await EnsureTablesAreReadableAsync(db, cancellationToken);
            return HealthCheckResult.Healthy();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return HealthCheckResult.Unhealthy(NotReady);
        }
    }

    private static Task<bool> IsRestrictedRoleAsync(VairasDbContext db, CancellationToken ct) =>
        db.Database.SqlQueryRaw<bool>(RestrictedRoleSql).SingleAsync(ct);

    /// <summary>
    /// The results are not used: each query throws when the table is missing or the runtime role may not read it,
    /// which is what a migration that was not applied or a lost grant looks like.
    /// </summary>
    private static async Task EnsureTablesAreReadableAsync(VairasDbContext db, CancellationToken ct)
    {
        await db.Users.AnyAsync(ct);
        await db.Students.AnyAsync(ct);
        await db.Teachers.AnyAsync(ct);
        await db.Administrators.AnyAsync(ct);
        await db.Operations.AnyAsync(ct);
        await db.Outbox.AnyAsync(ct);
    }
}
