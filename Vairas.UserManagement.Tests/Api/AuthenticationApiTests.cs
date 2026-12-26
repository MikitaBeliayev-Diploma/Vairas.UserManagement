namespace Vairas.UserManagement.Tests.Api;

[TestFixture, Category("Integration"), NonParallelizable]
public sealed class AuthenticationApiTests : IntegrationTestBase
{
    [TestCase("wrong-audience")]
    [TestCase("expired")]
    [TestCase("malformed")]
    public async Task RejectsInvalidUserTokens(string failure)
    {
        var token = failure switch
        {
            "wrong-audience" => Env.Dependencies.Token(Env.Identity.ToString(), "other-service"),
            "expired" => Env.Dependencies.Token(Env.Identity.ToString(), expires: DateTime.UtcNow.AddMinutes(-1)),
            _ => "not-a-token",
        };
        using var response = await Env.SendAsync(HttpMethod.Get, "/api/v1/users/me", token: token);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        Assert.That(await response.Content.ReadAsStringAsync(), Does.Not.Contain(token));
    }

    [Test]
    public async Task CurrentSessionAndDependencyFailuresFailClosed()
    {
        await CreateUser();
        Env.Dependencies.SessionActive = false;
        using var inactive = await Env.SendAsync(HttpMethod.Get, "/api/v1/users/me");
        Assert.That(inactive.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        Env.Dependencies.Unavailable = true;
        using var down = await Env.SendAsync(HttpMethod.Put, "/api/v1/users/me", Update(), Guid.NewGuid());
        Assert.That(down.StatusCode, Is.EqualTo(HttpStatusCode.ServiceUnavailable));
        await using var db = Env.AdminDb();
        Assert.That((await db.Users.SingleAsync()).Revision, Is.EqualTo(1));
    }

    [Test]
    public async Task AssistantActorIsResolvedOnlyForTheOwnersThatAdmitDelegatedTokens()
    {
        var userId = await CreateUser();
        var path = "/internal/v1/profiles/assistant-actor";
        var body = new { identityId = Env.Identity, sessionId = Guid.NewGuid() };
        // Vehicle Management resolves the actor of a delegated vehicle-list read (get_school_resources).
        using var vehicle = await Env.SendAsync(
            HttpMethod.Post,
            path,
            body,
            token: Env.Workload("vehicle-management", "profiles.binding.read")
        );
        var text = await vehicle.Content.ReadAsStringAsync();
        Assert.That(vehicle.StatusCode, Is.EqualTo(HttpStatusCode.OK), text);
        using (var json = JsonDocument.Parse(text))
        {
            Assert.That(json.RootElement.GetProperty("userId").GetGuid(), Is.EqualTo(userId));
        }

        using var other = await Env.SendAsync(
            HttpMethod.Post,
            path,
            body,
            token: Env.Workload("chat-backend", "profiles.binding.read")
        );
        Assert.That(other.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
    }
}
