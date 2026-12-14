using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vairas.UserManagement.Persistence.Migrations;

/// <summary>
/// Renames the labels of the three enum types to the snake_case form Npgsql maps C# enumerations to by default,
/// so the mapping no longer needs a custom name translator. Stored rows, the column default and the check constraint
/// reference a label by its identifier, so they follow the rename without being rewritten.
/// </summary>
public partial class LowercaseEnumLabels : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
        ALTER TYPE um_user_status RENAME VALUE 'Active' TO 'active';
        ALTER TYPE um_user_status RENAME VALUE 'Inactive' TO 'inactive';
        ALTER TYPE um_operation_outcome RENAME VALUE 'Applied' TO 'applied';
        ALTER TYPE um_operation_outcome RENAME VALUE 'Rejected' TO 'rejected';
        ALTER TYPE um_channel RENAME VALUE 'Web' TO 'web';
        ALTER TYPE um_channel RENAME VALUE 'MCP' TO 'mcp';
        ALTER TYPE um_channel RENAME VALUE 'Internal' TO 'internal';
        """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
        ALTER TYPE um_user_status RENAME VALUE 'active' TO 'Active';
        ALTER TYPE um_user_status RENAME VALUE 'inactive' TO 'Inactive';
        ALTER TYPE um_operation_outcome RENAME VALUE 'applied' TO 'Applied';
        ALTER TYPE um_operation_outcome RENAME VALUE 'rejected' TO 'Rejected';
        ALTER TYPE um_channel RENAME VALUE 'web' TO 'Web';
        ALTER TYPE um_channel RENAME VALUE 'mcp' TO 'MCP';
        ALTER TYPE um_channel RENAME VALUE 'internal' TO 'Internal';
        """);
    }
}
