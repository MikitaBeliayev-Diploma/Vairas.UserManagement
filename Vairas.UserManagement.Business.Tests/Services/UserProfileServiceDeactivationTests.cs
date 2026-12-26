namespace Vairas.UserManagement.Business.Tests.Services;

[TestFixture, Category("Unit")]
public sealed class UserProfileServiceDeactivationTests : ProfileServiceTestBase
{
    [Test]
    public async Task OperatorDeactivationWritesAnAtomicEventAndSecondCommandIsANoOp()
    {
        GivenUser();
        var target = GivenUser(actor: false);
        Access.PlatformOperatorIdentityIds = [Actor.IdentityId];
        var command = Command(ProfileCommandKind.Deactivate) with
        {
            TargetUserId = target.UserId,
            Reason = "account closed",
        };

        var first = await Execute(command);
        var second = await Execute(command with { OperationId = Guid.NewGuid(), ExpectedRevision = 2 });

        var message = OutboxMessages.Single();
        using var body = JsonDocument.Parse(message.Body);
        Assert.Multiple(() =>
        {
            Assert.That(first.ResultingRevision, Is.EqualTo(2));
            Assert.That(second.Code, Is.EqualTo("ALREADY_INACTIVE"));
            Assert.That(UpdatedUsers, Is.EqualTo(new[] { target }));
            Assert.That(target.Status, Is.EqualTo(UserStatus.Inactive));
            Assert.That(message.AggregateId, Is.EqualTo(target.UserId));
            Assert.That(message.AggregateVersion, Is.EqualTo(2));
            Assert.That(
                body.RootElement.GetProperty("payload").GetProperty("userId").GetGuid(),
                Is.EqualTo(target.UserId)
            );
            Assert.That(
                body.RootElement.GetProperty("headers").GetProperty("causationId").GetString(),
                Is.EqualTo(command.OperationId.ToString())
            );
            Assert.That(RecordedOperations.First().Reason, Is.EqualTo("account closed"));
        });
        VerifyCommitted(Times.Exactly(2));
    }

    // The rollback itself belongs to the database and is checked by the API integration tests;
    // here the service must let the failure through without committing.
    [Test]
    public void FailedSaveRollsBackProfileOperationAndOutboxTogether()
    {
        GivenUser();
        var target = GivenUser(actor: false);
        Access.PlatformOperatorIdentityIds = [Actor.IdentityId];
        UnitOfWork
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Storage unavailable"));

        Assert.ThrowsAsync<InvalidOperationException>(() =>
            Execute(Command(ProfileCommandKind.Deactivate) with { TargetUserId = target.UserId })
        );

        VerifyCommitted(Times.Never());
        Transaction.Verify(x => x.DisposeAsync(), Times.Once);
    }

    [Test]
    public async Task UnknownOperatorTargetProducesADurableNotFoundReceipt()
    {
        GivenUser();
        Access.PlatformOperatorIdentityIds = [Actor.IdentityId];

        var receipt = await Execute(Command(ProfileCommandKind.Deactivate) with { TargetUserId = Guid.NewGuid() });

        Assert.That(receipt.Code, Is.EqualTo("NOT_FOUND"));
        Assert.That(receipt.Outcome, Is.EqualTo(OperationOutcome.Rejected));
        Assert.That(RecordedOperations, Has.Count.EqualTo(1));
    }

    // Other services read this event from the bus: property names, their order and the omission of an
    // absent traceparent are part of the contract.
    [TestCase(null)]
    [TestCase("00-11111111111111111111111111111111-1111111111111111-01")]
    public async Task DeactivationEventKeepsItsExactJsonShape(string? traceParent)
    {
        Actor = Actor with { TraceParent = traceParent };
        GivenUser();
        var target = GivenUser(actor: false);
        Access.PlatformOperatorIdentityIds = [Actor.IdentityId];
        var command = Command(ProfileCommandKind.Deactivate) with { TargetUserId = target.UserId };

        await Execute(command);

        var message = OutboxMessages.Single();
        var trace = traceParent is null ? "" : $",\"traceparent\":\"{traceParent}\"";
        var expected =
            $"{{\"headers\":{{\"eventId\":\"{message.EventId:D}\",\"eventType\":\"UserDeactivated\",\"eventVersion\":1,"
            + "\"occurredAt\":\"2026-11-24T12:00:00+00:00\",\"producer\":\"user\",\"correlationId\":\"unit-correlation\","
            + $"\"causationId\":\"{command.OperationId:D}\",\"aggregateId\":\"{target.UserId:D}\",\"aggregateVersion\":2{trace}}},"
            + $"\"payload\":{{\"userId\":\"{target.UserId:D}\",\"deactivatedAt\":\"2026-11-24T12:00:00+00:00\"}}}}";
        Assert.Multiple(() =>
        {
            Assert.That(message.Body, Is.EqualTo(expected));
            Assert.That(message.EventType, Is.EqualTo("UserDeactivated"));
            Assert.That(message.CorrelationId, Is.EqualTo("unit-correlation"));
            Assert.That(message.TraceParent, Is.EqualTo(traceParent));
            Assert.That(message.OccurredAt, Is.EqualTo(Start));
            Assert.That(message.NextAttemptAt, Is.EqualTo(Start));
        });
    }
}
