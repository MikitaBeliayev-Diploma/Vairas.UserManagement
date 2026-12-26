namespace Vairas.UserManagement.Tests.Api;

[TestFixture, Category("Integration"), NonParallelizable]
public sealed class InternalApiTests : IntegrationTestBase
{
    [Test]
    public async Task WorkloadAndScopeAreBothRequiredForContacts()
    {
        var userId = await CreateUser();
        var path = $"/internal/v1/users/{userId}/contact";
        using var user = await Env.SendAsync(HttpMethod.Get, path);
        Assert.That(user.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        using var scopeMissing = await Env.SendAsync(HttpMethod.Get, path, token: Env.Workload("notifications", ""));
        Assert.That(scopeMissing.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
        using var wrongClient = await Env.SendAsync(
            HttpMethod.Get,
            path,
            token: Env.Workload("school", "profiles.contact.read")
        );
        Assert.That(wrongClient.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
        using var allowed = await Env.SendAsync(
            HttpMethod.Get,
            path,
            token: Env.Workload("notifications", "profiles.contact.read")
        );
        Assert.That(allowed.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        using var json = JsonDocument.Parse(await allowed.Content.ReadAsStringAsync());
        Assert.That(json.RootElement.GetProperty("email").ValueKind, Is.EqualTo(JsonValueKind.Null));
    }

    [Test]
    public async Task NamesNeedTheirOwnScopeAndExposeNoContacts()
    {
        var userId = await CreateUser();
        using var created = await Env.SendAsync(
            HttpMethod.Post,
            "/api/v1/users/me/student-profile",
            new { },
            Guid.NewGuid()
        );
        Assert.That(created.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        var path = "/internal/v1/users/names";
        var body = new { userIds = new[] { userId, Guid.NewGuid() } };
        using var noScope = await Env.SendAsync(
            HttpMethod.Post,
            path,
            body,
            token: Env.Workload("school", "profiles.binding.read")
        );
        Assert.That(noScope.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
        using var wrongClient = await Env.SendAsync(
            HttpMethod.Post,
            path,
            body,
            token: Env.Workload("notifications", "profiles.names.read")
        );
        Assert.That(wrongClient.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
        using var allowed = await Env.SendAsync(
            HttpMethod.Post,
            path,
            body,
            token: Env.Workload("school", "profiles.names.read")
        );
        var text = await allowed.Content.ReadAsStringAsync();
        Assert.That(allowed.StatusCode, Is.EqualTo(HttpStatusCode.OK), text);
        using var json = JsonDocument.Parse(text);
        var person = json.RootElement.EnumerateArray().Single();
        Assert.That(person.GetProperty("userId").GetGuid(), Is.EqualTo(userId));
        Assert.That(person.GetProperty("firstName").GetString(), Is.Not.Empty);
        Assert.That(person.GetProperty("studentId").ValueKind, Is.EqualTo(JsonValueKind.String));
        Assert.That(person.GetProperty("teacherId").ValueKind, Is.EqualTo(JsonValueKind.Null));
        Assert.That(
            text,
            Does.Not.Contain("email")
                .IgnoreCase.And.Not.Contain("phone")
                .IgnoreCase.And.Not.Contain("identity")
                .IgnoreCase
        );
        foreach (
            var invalid in new object[]
            {
                new { userIds = Array.Empty<Guid>() },
                new { userIds = new[] { userId, userId } },
                new { userIds = Enumerable.Range(0, 501).Select(_ => Guid.NewGuid()).ToArray() },
            }
        )
        {
            using var refused = await Env.SendAsync(
                HttpMethod.Post,
                path,
                invalid,
                token: Env.Workload("school", "profiles.names.read")
            );
            Assert.That(refused.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }
    }

    [Test]
    public async Task InternalStatusAndRoleBindingExposeOnlyDocumentedProjection()
    {
        var userId = await CreateUser();
        using var created = await Env.SendAsync(
            HttpMethod.Post,
            "/api/v1/users/me/student-profile",
            new { },
            Guid.NewGuid()
        );
        using var receipt = JsonDocument.Parse(await created.Content.ReadAsStringAsync());
        var roleId = receipt.RootElement.GetProperty("targetId").GetGuid();
        var workload = Env.Workload("school", "profiles.status.read profiles.binding.read");
        using var status = await Env.SendAsync(HttpMethod.Get, $"/internal/v1/users/{userId}/status", token: workload);
        using var binding = await Env.SendAsync(
            HttpMethod.Get,
            $"/internal/v1/profiles/student/{roleId}",
            token: workload
        );
        Assert.That(status.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(binding.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        using var result = JsonDocument.Parse(await binding.Content.ReadAsStringAsync());
        Assert.That(result.RootElement.GetProperty("userId").GetGuid(), Is.EqualTo(userId));
        Assert.That(result.RootElement.GetProperty("active").GetBoolean(), Is.True);
        Assert.That(result.RootElement.TryGetProperty("emailAddress", out _), Is.False);
    }
}
