using Microsoft.EntityFrameworkCore;
using Npgsql;
using Vairas.UserManagement.Domain.Constants;
using Vairas.UserManagement.Domain.Exceptions;
using Vairas.UserManagement.Domain.Metadata;

namespace Vairas.UserManagement.Persistence;

/// <summary>
/// Translates provider-specific failures to application exceptions at the persistence boundary, so the API layer never
/// classifies EF Core, Npgsql or SQLSTATE values. Original exceptions are kept as inner exceptions for diagnostics.
/// </summary>
public static class DatabaseExceptionTranslator
{
    /// <summary>
    /// Constraints whose violation is an expected business outcome. Anything else that fires a foreign-key or check
    /// constraint is treated as an unexpected integrity failure (see <see cref="PersistenceFailureException"/>).
    /// </summary>
    private static readonly HashSet<string> BusinessConstraints = new(StringComparer.Ordinal);

    // Only demonstrated schema constraints represent expected operation conflicts. Unknown uniqueness is an integrity defect.
    private static readonly HashSet<string> UniqueConflicts = new(StringComparer.Ordinal)
    {
        UserProfileMetadata.IdentityIdUniqueConstraint,
        StudentProfileMetadata.UserIdUniqueConstraint,
        TeacherProfileMetadata.UserIdUniqueConstraint,
        AdministratorProfileMetadata.UserIdUniqueConstraint,
    };
    private static readonly HashSet<string> ExclusionConflicts = new(StringComparer.Ordinal) { };

    public static Exception? Translate(Exception exception)
    {
        if (exception is OperationCanceledException or VairasBaseException or PersistenceFailureException)
        {
            return null;
        }

        if (exception is DbUpdateConcurrencyException)
        {
            return new ConflictException(ErrorCodes.RevisionConflict, ErrorMessages.RevisionConflict, exception);
        }

        var postgres =
            exception as PostgresException ?? (exception as DbUpdateException)?.InnerException as PostgresException;
        if (postgres is not null)
        {
            return postgres.SqlState switch
            {
                PostgresErrorCodes.UniqueViolation
                    when postgres.ConstraintName is { } unique && UniqueConflicts.Contains(unique) =>
                    new ConflictException(ErrorCodes.ResourceConflict, ErrorMessages.ResourceConflict, exception),
                PostgresErrorCodes.SerializationFailure
                or PostgresErrorCodes.DeadlockDetected
                or PostgresErrorCodes.LockNotAvailable => new ServiceUnavailableException(
                    ErrorCodes.DatabaseUnavailable,
                    ErrorMessages.DatabaseUnavailable,
                    exception
                ),
                PostgresErrorCodes.ForeignKeyViolation
                or PostgresErrorCodes.CheckViolation
                    when postgres.ConstraintName is { } name && BusinessConstraints.Contains(name) =>
                    new ConflictException(
                        ErrorCodes.BusinessRuleRejected,
                        ErrorMessages.BusinessRuleRejected,
                        exception
                    ),
                _ => new PersistenceFailureException(postgres.SqlState, postgres.ConstraintName, exception),
            };
        }

        if (exception is NpgsqlException { IsTransient: true })
        {
            return new ServiceUnavailableException(
                ErrorCodes.DatabaseUnavailable,
                ErrorMessages.DatabaseUnavailable,
                exception
            );
        }

        if (exception is DbUpdateException)
        {
            return new PersistenceFailureException(null, null, exception);
        }

        return null;
    }

    /// <summary>Runs a database operation and throws the translated exception when the failure is recognised.</summary>
    public static async Task<T> GuardAsync<T>(Func<Task<T>> operation)
    {
        try
        {
            return await operation();
        }
        catch (Exception e) when (Translate(e) is not null)
        {
            throw Translate(e)!;
        }
    }

    public static async Task GuardAsync(Func<Task> operation)
    {
        try
        {
            await operation();
        }
        catch (Exception e) when (Translate(e) is not null)
        {
            throw Translate(e)!;
        }
    }
}
