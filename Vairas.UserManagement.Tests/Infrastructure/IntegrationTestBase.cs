namespace Vairas.UserManagement.Tests.Infrastructure;

/// <summary>
/// An integration test calls the API over HTTP against the shared PostgreSQL database.
/// Every test starts from empty tables and a fresh user identity.
/// </summary>
public abstract class IntegrationTestBase
{
    protected TestEnvironment Env { get; private set; } = null!;

    [OneTimeSetUp]
    public async Task Start()
    {
        Env = await SharedTestEnvironment.GetAsync();
    }

    [SetUp]
    public Task Reset()
    {
        return Env.ResetAsync();
    }

    protected async Task<Guid> CreateUser(string? token = null)
    {
        using var response = await Env.CreateAsync(token: token);
        Assert.That(
            response.StatusCode,
            Is.EqualTo(HttpStatusCode.Created),
            await response.Content.ReadAsStringAsync()
        );
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.That(response.Headers.Location, Is.Not.Null);
        return json.RootElement.GetProperty("targetId").GetGuid();
    }

    protected static object Update(long revision = 1, string name = "Changed")
    {
        return new
        {
            firstName = name,
            lastName = "User",
            emailAddress = (string?)null,
            phoneNumber = "+37000000000",
            expectedRevision = revision,
        };
    }
}
