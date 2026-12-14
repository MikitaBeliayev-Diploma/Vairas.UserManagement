namespace Vairas.UserManagement.Tests.Database;

[TestFixture, Category("Integration"), NonParallelizable]
public sealed class SchemaTests : IntegrationTestBase
{
    [Test]
    public async Task MigrationsAndSchemaAreUsableAndRepeatable()
    {
        await using var db = Env.AdminDb();
        await db.Database.MigrateAsync();
        Assert.That((await db.Database.GetAppliedMigrationsAsync()).Count(), Is.EqualTo(3));
        Assert.That(db.Database.HasPendingModelChanges(), Is.False);
        await using var connection = new NpgsqlConnection(Env.Database.GetConnectionString());
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(
            "SELECT count(*) FROM information_schema.columns WHERE table_schema='public' AND table_name IN ('user_profile','student_profile','teacher_profile','administrator_profile','profile_operation')",
            connection
        );
        Assert.That(await command.ExecuteScalarAsync(), Is.EqualTo(37L));
        await using var fk = new NpgsqlCommand(
            "SELECT count(*) FROM pg_constraint WHERE contype='f' AND condeferrable",
            connection
        );
        Assert.That(await fk.ExecuteScalarAsync(), Is.EqualTo(3L));
    }

    [Test]
    public async Task FailedAuditInsertRollsBackProfileAndOutbox()
    {
        var target = await CreateUser();
        var token = Env.Dependencies.Token(TestEnvironment.OperatorIdentity.ToString());
        await CreateUser(token);
        await using var db = Env.AdminDb();
        await db.Database.ExecuteSqlRawAsync(
            """
            CREATE FUNCTION test_reject_audit() RETURNS trigger LANGUAGE plpgsql AS $$ BEGIN RAISE EXCEPTION 'test-only'; END $$;
            CREATE TRIGGER test_reject BEFORE INSERT ON profile_operation FOR EACH ROW EXECUTE FUNCTION test_reject_audit();
            """
        );
        try
        {
            using var response = await Env.SendAsync(
                HttpMethod.Post,
                $"/internal/v1/users/{target}/deactivate",
                new { expectedRevision = 1 },
                Guid.NewGuid(),
                Env.Workload("operators", "profiles.deactivate"),
                token
            );
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
            Assert.That((await db.Users.SingleAsync(x => x.UserId == target)).Status, Is.EqualTo(UserStatus.Active));
            Assert.That(await db.Outbox.CountAsync(), Is.Zero);
        }
        finally
        {
            await db.Database.ExecuteSqlRawAsync(
                "DROP TRIGGER test_reject ON profile_operation; DROP FUNCTION test_reject_audit()"
            );
        }
    }

    [Test]
    public async Task RuntimeCannotRewriteAuditOrDeleteProfiles()
    {
        await CreateUser();
        using var scope = Env.Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<VairasDbContext>();
        var audit = Assert.ThrowsAsync<PostgresException>(async () =>
            await db.Database.ExecuteSqlRawAsync("UPDATE profile_operation SET outcome_code='tampered'")
        );
        Assert.That(audit!.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege));
        var delete = Assert.ThrowsAsync<PostgresException>(async () =>
            await db.Database.ExecuteSqlRawAsync("DELETE FROM user_profile")
        );
        Assert.That(delete!.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege));
    }
}
