namespace Vairas.UserManagement.Tests.Api;

[TestFixture, Category("Integration"), NonParallelizable]
public sealed class OperatorApiTests : IntegrationTestBase
{
    [Test]
    public async Task DeactivationRequiresOperatorAndAtomicallyCreatesOneOutboxEvent()
    {
        var userId = await CreateUser();
        var workload = Env.Workload("operators", "profiles.deactivate");
        var path = $"/internal/v1/users/{userId}/deactivate";
        using var forbidden = await Env.SendAsync(
            HttpMethod.Post,
            path,
            new { expectedRevision = 1 },
            Guid.NewGuid(),
            workload,
            Env.Token
        );
        Assert.That(forbidden.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
        var opToken = Env.Dependencies.Token(TestEnvironment.OperatorIdentity.ToString());
        await CreateUser(opToken);
        var operation = Guid.NewGuid();
        using var result = await Env.SendAsync(
            HttpMethod.Post,
            path,
            new { expectedRevision = 1 },
            operation,
            workload,
            opToken
        );
        Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.OK), await result.Content.ReadAsStringAsync());
        using var repeat = await Env.SendAsync(
            HttpMethod.Post,
            path,
            new { expectedRevision = 1 },
            operation,
            workload,
            opToken
        );
        Assert.That(repeat.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        using var current = await Env.SendAsync(HttpMethod.Get, "/api/v1/users/me");
        Assert.That(current.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
        await using var db = Env.AdminDb();
        Assert.That(await db.Outbox.CountAsync(), Is.EqualTo(1));
        var message = await db.Outbox.SingleAsync();
        using var json = JsonDocument.Parse(message.Body);
        Assert.That(
            json.RootElement.GetProperty("headers").GetProperty("eventType").GetString(),
            Is.EqualTo("UserDeactivated")
        );
        Assert.That(json.RootElement.GetProperty("payload").TryGetProperty("schoolId", out _), Is.False);
    }

    [Test]
    public async Task BootstrapRequiresBothWorkloadAndActivePlatformOperator()
    {
        var target = await CreateUser();
        var token = Env.Dependencies.Token(TestEnvironment.OperatorIdentity.ToString());
        await CreateUser(token);
        using var response = await Env.SendAsync(
            HttpMethod.Post,
            $"/internal/v1/users/{target}/administrator-profile/bootstrap",
            new { schoolId = Guid.NewGuid() },
            Guid.NewGuid(),
            Env.Workload("operators", "profiles.bootstrap"),
            token
        );
        Assert.That(
            response.StatusCode,
            Is.EqualTo(HttpStatusCode.Created),
            await response.Content.ReadAsStringAsync()
        );
        await using var db = Env.AdminDb();
        Assert.That(await db.Administrators.CountAsync(x => x.UserId == target), Is.EqualTo(1));
    }
}
