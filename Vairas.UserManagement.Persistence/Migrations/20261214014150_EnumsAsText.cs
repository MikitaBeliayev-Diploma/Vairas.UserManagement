using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vairas.UserManagement.Persistence.Migrations;

/// <summary>
/// Stores the user status, the operation outcome and the channel as text holding the C# name of the value
/// (Active, Applied, MCP) and drops the three enum types. The labels are renamed to the C# names first, so the
/// columns convert by a plain cast and no row is rewritten by hand.
/// </summary>
public partial class EnumsAsText : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
        ALTER TABLE profile_operation DROP CONSTRAINT um_mcp_write_confirmation;
        ALTER TABLE user_profile ALTER COLUMN status DROP DEFAULT;

        ALTER TYPE um_user_status RENAME VALUE 'active' TO 'Active';
        ALTER TYPE um_user_status RENAME VALUE 'inactive' TO 'Inactive';
        ALTER TYPE um_operation_outcome RENAME VALUE 'applied' TO 'Applied';
        ALTER TYPE um_operation_outcome RENAME VALUE 'rejected' TO 'Rejected';
        ALTER TYPE um_channel RENAME VALUE 'web' TO 'Web';
        ALTER TYPE um_channel RENAME VALUE 'mcp' TO 'MCP';
        ALTER TYPE um_channel RENAME VALUE 'internal' TO 'Internal';

        ALTER TABLE user_profile ALTER COLUMN status TYPE text USING status::text;
        ALTER TABLE profile_operation
            ALTER COLUMN outcome TYPE text USING outcome::text,
            ALTER COLUMN channel TYPE text USING channel::text;

        ALTER TABLE user_profile ALTER COLUMN status SET DEFAULT 'Active';
        ALTER TABLE profile_operation ADD CONSTRAINT um_mcp_write_confirmation
            CHECK (channel <> 'MCP' OR outcome <> 'Applied' OR confirmation_id IS NOT NULL);

        DROP TYPE um_user_status;
        DROP TYPE um_operation_outcome;
        DROP TYPE um_channel;
        """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
        CREATE TYPE um_user_status AS ENUM ('active', 'inactive');
        CREATE TYPE um_operation_outcome AS ENUM ('applied', 'rejected');
        CREATE TYPE um_channel AS ENUM ('web', 'mcp', 'internal');

        ALTER TABLE profile_operation DROP CONSTRAINT um_mcp_write_confirmation;
        ALTER TABLE user_profile ALTER COLUMN status DROP DEFAULT;

        ALTER TABLE user_profile ALTER COLUMN status TYPE um_user_status USING lower(status)::um_user_status;
        ALTER TABLE profile_operation
            ALTER COLUMN outcome TYPE um_operation_outcome USING lower(outcome)::um_operation_outcome,
            ALTER COLUMN channel TYPE um_channel USING lower(channel)::um_channel;

        ALTER TABLE user_profile ALTER COLUMN status SET DEFAULT 'active';
        ALTER TABLE profile_operation ADD CONSTRAINT um_mcp_write_confirmation
            CHECK (channel <> 'mcp' OR outcome <> 'applied' OR confirmation_id IS NOT NULL);
        """);
    }
}
