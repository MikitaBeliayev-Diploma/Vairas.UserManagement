namespace Vairas.UserManagement.Tests.Api;

[TestFixture, Category("Integration"), NonParallelizable]
public sealed class IdempotencyApiTests : IntegrationTestBase
{
    [Test]
    public async Task ParallelRetriesCreateOnlyOneProfileAndOneOperation()
    {
        var operation = Guid.NewGuid();
        var responses = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Env.CreateAsync(operation)));
        foreach (var response in responses)
        {
            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.Created),
                await response.Content.ReadAsStringAsync()
            );
        }

        var bodies = await Task.WhenAll(responses.Select(x => x.Content.ReadAsStringAsync()));
        Assert.That(bodies.Distinct().Count(), Is.EqualTo(1));
        foreach (var response in responses)
        {
            response.Dispose();
        }

        await using var db = Env.AdminDb();
        Assert.That(await db.Users.CountAsync(), Is.EqualTo(1));
        Assert.That(await db.Operations.CountAsync(), Is.EqualTo(1));
    }

    [Test]
    public async Task ParallelDifferentCommandsAtSameRevisionOnlyApplyOne()
    {
        await CreateUser();
        var responses = await Task.WhenAll(
            Enumerable
                .Range(0, 5)
                .Select(i =>
                    Env.SendAsync(HttpMethod.Put, "/api/v1/users/me", Update(name: "Name" + i), Guid.NewGuid())
                )
        );
        Assert.That(responses.Count(x => x.StatusCode == HttpStatusCode.OK), Is.EqualTo(1));
        Assert.That(responses.Count(x => x.StatusCode == HttpStatusCode.Conflict), Is.EqualTo(4));
        foreach (var response in responses)
        {
            response.Dispose();
        }

        await using var db = Env.AdminDb();
        Assert.That((await db.Users.SingleAsync()).Revision, Is.EqualTo(2));
        Assert.That(await db.Operations.CountAsync(x => x.Outcome == OperationOutcome.Rejected), Is.EqualTo(4));
    }

    [Test]
    public async Task RetryReturnsOriginalReceiptAndDifferentPayloadConflicts()
    {
        await CreateUser();
        var operation = Guid.NewGuid();
        using var original = await Env.SendAsync(HttpMethod.Put, "/api/v1/users/me", Update(), operation);
        using var next = await Env.SendAsync(HttpMethod.Put, "/api/v1/users/me", Update(2, "Later"), Guid.NewGuid());
        using var retry = await Env.SendAsync(HttpMethod.Put, "/api/v1/users/me", Update(), operation);
        Assert.That(await retry.Content.ReadAsStringAsync(), Is.EqualTo(await original.Content.ReadAsStringAsync()));
        using var changed = await Env.SendAsync(HttpMethod.Put, "/api/v1/users/me", Update(1, "Different"), operation);
        Assert.That(changed.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
    }

    [Test]
    public async Task CompletedRetryStillRequiresCurrentSessionAdmission()
    {
        var operation = Guid.NewGuid();
        using var first = await Env.CreateAsync(operation);
        Env.Dependencies.SessionActive = false;
        using var retry = await Env.CreateAsync(operation);
        Assert.That(retry.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    [Test]
    public async Task OperationKeyCannotExposeAnotherUsersReceipt()
    {
        var operation = Guid.NewGuid();
        using var first = await Env.CreateAsync(operation);
        using var firstJson = JsonDocument.Parse(await first.Content.ReadAsStringAsync());
        var targetId = firstJson.RootElement.GetProperty("targetId").GetString();
        using var other = await Env.CreateAsync(operation, Env.Dependencies.Token(Guid.NewGuid().ToString()));
        Assert.That(other.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
        Assert.That(await other.Content.ReadAsStringAsync(), Does.Not.Contain(targetId));
    }
}
