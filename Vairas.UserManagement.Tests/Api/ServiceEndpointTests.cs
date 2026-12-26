namespace Vairas.UserManagement.Tests.Api;

[TestFixture, Category("Integration"), NonParallelizable]
public sealed class ServiceEndpointTests : IntegrationTestBase
{
    [Test]
    public async Task HealthAndOpenApiAreAvailable()
    {
        Assert.That((await Env.Client.GetAsync("/health/live")).StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That((await Env.Client.GetAsync("/health/ready")).StatusCode, Is.EqualTo(HttpStatusCode.OK));
        using var response = await Env.Client.GetAsync("/openapi/v1.json");
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var text = await response.Content.ReadAsStringAsync();
        Assert.That(text, Does.Contain("/api/v1/users/me").And.Contain("/internal/v1/users/{userId}/status"));
    }

    [Test]
    public async Task MissingDatabasePermissionFailsReadinessButNotLiveness()
    {
        await using var db = Env.AdminDb();
        await Env.Database.SetOutboxReadAsync(false);
        try
        {
            Assert.That(
                (await Env.Client.GetAsync("/health/ready")).StatusCode,
                Is.EqualTo(HttpStatusCode.ServiceUnavailable)
            );
            Assert.That((await Env.Client.GetAsync("/health/live")).StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }
        finally
        {
            await Env.Database.SetOutboxReadAsync(true);
        }
    }
}
