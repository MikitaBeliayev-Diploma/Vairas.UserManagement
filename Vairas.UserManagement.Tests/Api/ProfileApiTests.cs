namespace Vairas.UserManagement.Tests.Api;

[TestFixture, Category("Integration"), NonParallelizable]
public sealed class ProfileApiTests : IntegrationTestBase
{
    [Test]
    public async Task CreatesReadsAndUpdatesProfileThroughRuntimeRole()
    {
        using (var scope = Env.Factory.Services.CreateScope())
        {
            Assert.That(await scope.ServiceProvider.GetRequiredService<VairasDbContext>().Users.AnyAsync(), Is.False);
        }

        var id = await CreateUser();
        using var get = await Env.SendAsync(HttpMethod.Get, "/api/v1/users/me");
        Assert.That(get.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        using var json = JsonDocument.Parse(await get.Content.ReadAsStringAsync());
        Assert.That(json.RootElement.GetProperty("userId").GetGuid(), Is.EqualTo(id));
        Assert.That(json.RootElement.GetProperty("emailAddress").ValueKind, Is.EqualTo(JsonValueKind.Null));
        Assert.That(json.RootElement.TryGetProperty("identityId", out _), Is.False);
        using var update = await Env.SendAsync(HttpMethod.Put, "/api/v1/users/me", Update(), Guid.NewGuid());
        Assert.That(update.StatusCode, Is.EqualTo(HttpStatusCode.OK), await update.Content.ReadAsStringAsync());
        await using var db = Env.AdminDb();
        var user = await db.Users.SingleAsync();
        Assert.That(user.Revision, Is.EqualTo(2));
        Assert.That(user.FirstName, Is.EqualTo("Changed"));
    }

    [TestCase("student")]
    [TestCase("teacher")]
    [TestCase("administrator")]
    public async Task RoleIdRemainsStableAcrossCommands(string role)
    {
        await CreateUser();
        object request = role == "student" ? new { } : new { schoolId = Guid.NewGuid(), invitationId = Guid.NewGuid() };
        using var first = await Env.SendAsync(
            HttpMethod.Post,
            $"/api/v1/users/me/{role}-profile",
            request,
            Guid.NewGuid()
        );
        Assert.That(first.StatusCode, Is.EqualTo(HttpStatusCode.Created), await first.Content.ReadAsStringAsync());
        using var second = await Env.SendAsync(
            HttpMethod.Post,
            $"/api/v1/users/me/{role}-profile",
            request,
            Guid.NewGuid()
        );
        Assert.That(second.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        using var get = await Env.SendAsync(HttpMethod.Get, $"/api/v1/users/me/{role}-profile");
        Assert.That(get.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        using var firstJson = JsonDocument.Parse(await first.Content.ReadAsStringAsync());
        using var secondJson = JsonDocument.Parse(await second.Content.ReadAsStringAsync());
        Assert.That(
            firstJson.RootElement.GetProperty("targetId").GetGuid(),
            Is.EqualTo(secondJson.RootElement.GetProperty("targetId").GetGuid())
        );
    }

    [TestCase("denied")]
    [TestCase("wrong-target")]
    [TestCase("expired")]
    public async Task StaffProfileRequiresCurrentExactSchoolAuthority(string failure)
    {
        await CreateUser();
        Env.Dependencies.SchoolAllowed = failure != "denied";
        Env.Dependencies.WrongAuthorityTarget = failure == "wrong-target";
        Env.Dependencies.ExpiredAuthority = failure == "expired";
        using var response = await Env.SendAsync(
            HttpMethod.Post,
            "/api/v1/users/me/teacher-profile",
            new { schoolId = Guid.NewGuid(), invitationId = Guid.NewGuid() },
            Guid.NewGuid()
        );
        Assert.That(
            response.StatusCode,
            Is.EqualTo(failure == "expired" ? HttpStatusCode.ServiceUnavailable : HttpStatusCode.Forbidden)
        );
        await using var db = Env.AdminDb();
        Assert.That(await db.Teachers.CountAsync(), Is.Zero);
    }

    [Test]
    public async Task MissingInvitationIsInvalid()
    {
        await CreateUser();
        using var response = await Env.SendAsync(
            HttpMethod.Post,
            "/api/v1/users/me/teacher-profile",
            new { },
            Guid.NewGuid()
        );
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [TestCase("identityId")]
    [TestCase("status")]
    [TestCase("userId")]
    public async Task RejectsOverposting(string field)
    {
        var body = new Dictionary<string, object?>
        {
            ["firstName"] = "Test",
            ["lastName"] = "User",
            ["emailAddress"] = null,
            ["phoneNumber"] = null,
            [field] = Guid.NewGuid().ToString(),
        };
        using var response = await Env.SendAsync(HttpMethod.Post, "/api/v1/users/me", body, Guid.NewGuid());
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test]
    public async Task RequiresOperationIdAndValidRevision()
    {
        using var missing = await Env.SendAsync(HttpMethod.Post, "/api/v1/users/me", Update());
        Assert.That(missing.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        await CreateUser();
        using var stale = await Env.SendAsync(HttpMethod.Put, "/api/v1/users/me", Update(9), Guid.NewGuid());
        Assert.That(stale.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
        Assert.That(stale.Headers.GetValues("X-Correlation-ID").Single(), Is.EqualTo("integration-test"));
    }

    [TestCase("GET")]
    [TestCase("PUT")]
    public async Task DelegatedProfileRoutesDoNotExist(string method)
    {
        await CreateUser();
        using var response = await Env.SendAsync(
            new HttpMethod(method),
            "/internal/v1/delegated/users/me",
            method == "GET"
                ? null
                : new
                {
                    firstName = "Changed",
                    lastName = "User",
                    emailAddress = (string?)null,
                    phoneNumber = (string?)null,
                    expectedRevision = 1,
                },
            Guid.NewGuid(),
            Env.Workload("operators", "profiles.deactivate"),
            Env.Token
        );
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        await using var db = Env.AdminDb();
        Assert.That((await db.Users.SingleAsync()).Revision, Is.EqualTo(1));
    }
}
