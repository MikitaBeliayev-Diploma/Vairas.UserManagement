namespace Vairas.UserManagement.Tests.Database;

[TestFixture, Category("Integration"), NonParallelizable]
public sealed class OutboxDeliveryTests : IntegrationTestBase
{
    [Test]
    public async Task OutboxFailureSchedulesRetryWithoutChangingPayload()
    {
        await using var db = Env.AdminDb();
        var id = Guid.NewGuid();
        db.Outbox.Add(
            new()
            {
                EventId = id,
                AggregateId = Guid.NewGuid(),
                AggregateVersion = 2,
                EventType = "UserDeactivated",
                Body = "{\"test\":true}",
                CorrelationId = "test",
                OccurredAt = DateTimeOffset.UtcNow,
                NextAttemptAt = DateTimeOffset.UtcNow,
            }
        );
        await db.SaveChangesAsync();
        var store = new OutboxRepository(db, TimeProvider.System);
        Assert.That((await store.GetBacklogAsync(default)).Pending, Is.EqualTo(1));
        var first = await store.ClaimAsync(TimeSpan.FromMinutes(1), default);
        await store.FailAsync(id, first!.LeaseId!.Value, TimeSpan.FromMinutes(1), "PUBLISH_FAILED", default);
        Assert.That(await store.ClaimAsync(TimeSpan.FromMinutes(1), default), Is.Null);
        var retained = await db.Outbox.AsNoTracking().SingleAsync();
        Assert.That(retained.PublishedAt, Is.Null);
        Assert.That(retained.LastErrorCode, Is.EqualTo("PUBLISH_FAILED"));
        Assert.That(JsonDocument.Parse(retained.Body).RootElement.GetProperty("test").GetBoolean(), Is.True);
    }

    [Test]
    public async Task OutboxLeasesRecoverAndStaleWorkerCannotAcknowledgeNewLease()
    {
        await using var db = Env.AdminDb();
        var id = Guid.NewGuid();
        db.Outbox.Add(
            new()
            {
                EventId = id,
                AggregateId = Guid.NewGuid(),
                AggregateVersion = 1,
                EventType = "UserDeactivated",
                Body = "{}",
                CorrelationId = "test",
                OccurredAt = DateTimeOffset.UtcNow,
                NextAttemptAt = DateTimeOffset.UtcNow,
            }
        );
        await db.SaveChangesAsync();
        var store = new OutboxRepository(db, TimeProvider.System);
        var first = await store.ClaimAsync(TimeSpan.Zero, default);
        var second = await store.ClaimAsync(TimeSpan.FromMinutes(1), default);
        Assert.That(second!.EventId, Is.EqualTo(id));
        Assert.That(second.LeaseId, Is.Not.EqualTo(first!.LeaseId));
        await store.CompleteAsync(id, first.LeaseId!.Value, default);
        Assert.That((await db.Outbox.AsNoTracking().SingleAsync()).PublishedAt, Is.Null);
        await store.CompleteAsync(id, second.LeaseId!.Value, default);
        Assert.That((await db.Outbox.AsNoTracking().SingleAsync()).PublishedAt, Is.Not.Null);
    }
}
