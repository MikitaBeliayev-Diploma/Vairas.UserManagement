using Microsoft.EntityFrameworkCore;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Persistence.DataAccess;

public static class DatabaseOptions
{
    /// <summary>
    /// Connects to PostgreSQL and maps the C# enumerations to the database enum types. The mapping also puts the
    /// types into the EF model, and their labels are the snake_case form of the C# names (Active → active).
    /// </summary>
    public static DbContextOptionsBuilder UseVairasPostgres(this DbContextOptionsBuilder builder, string connection) =>
        builder.UseNpgsql(connection, options =>
        {
            options.MapEnum<UserStatus>("um_user_status");
            options.MapEnum<OperationOutcome>("um_operation_outcome");
            options.MapEnum<OperationChannel>("um_channel");
        });
}
