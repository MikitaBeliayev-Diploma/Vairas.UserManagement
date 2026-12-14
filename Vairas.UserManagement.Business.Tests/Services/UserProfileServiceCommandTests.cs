namespace Vairas.UserManagement.Business.Tests.Services;

[TestFixture, Category("Unit")]
public sealed class UserProfileServiceCommandTests : ProfileServiceTestBase
{
    [Test]
    public async Task CreatingOwnProfilePersistsIdentityAndReplayReturnsTheSameReceipt()
    {
        Clock.SetUtcNow(Start.AddTicks(7));
        var command = Command(ProfileCommandKind.CreateUser) with
        {
            EmailAddress = "grace@example.test",
            PhoneNumber = "+123",
        };

        var first = await Execute(command);
        var user = AddedUsers.Single();
        GivenStored(user);
        GivenRecorded(RecordedOperations.Single());
        var replay = await Execute(command);

        Assert.Multiple(() =>
        {
            Assert.That(first.Outcome, Is.EqualTo(OperationOutcome.Applied));
            Assert.That(replay, Is.EqualTo(first));
            Assert.That(user.IdentityId, Is.EqualTo(Actor.IdentityId));
            Assert.That(user.EmailAddress, Is.EqualTo(command.EmailAddress));
            Assert.That(user.PhoneNumber, Is.EqualTo(command.PhoneNumber));
            Assert.That(first.RecordedAt.Ticks % 10, Is.Zero);
            Assert.That(AddedUsers, Has.Count.EqualTo(1));
            Assert.That(RecordedOperations, Has.Count.EqualTo(1));
        });
    }

    [Test]
    public async Task AnotherCreateIsRecordedAsRejectedWithoutReplacingTheExistingProfile()
    {
        var user = GivenUser();

        var receipt = await Execute(Command(ProfileCommandKind.CreateUser));

        Assert.That(receipt.Code, Is.EqualTo("PROFILE_EXISTS"));
        Assert.That(receipt.Outcome, Is.EqualTo(OperationOutcome.Rejected));
        Assert.That(receipt.TargetId, Is.EqualTo(user.UserId));
        Assert.That(AddedUsers, Is.Empty);
    }

    [Test]
    public async Task UpdateChangesOnlyEditableFieldsAndAdvancesRevision()
    {
        var user = GivenUser();
        var (identityId, createdAt) = (user.IdentityId, user.CreatedAt);

        var receipt = await Execute(Command());

        var updated = UpdatedUsers.Single();
        Assert.Multiple(() =>
        {
            Assert.That(updated.UserId, Is.EqualTo(user.UserId));
            Assert.That(updated.FirstName, Is.EqualTo("Grace"));
            Assert.That(updated.LastName, Is.EqualTo("Hopper"));
            Assert.That(updated.EmailAddress, Is.Null);
            Assert.That(updated.IdentityId, Is.EqualTo(identityId));
            Assert.That(updated.CreatedAt, Is.EqualTo(createdAt));
            Assert.That(updated.UpdatedAt, Is.EqualTo(Start));
            Assert.That(receipt.ResultingRevision, Is.EqualTo(2));
            Assert.That(OutboxMessages, Is.Empty);
        });
    }

    [Test]
    public async Task RevisionConflictIsDurableAndReplayDoesNotApplyTheUpdate()
    {
        var user = GivenUser();
        var command = Command() with { ExpectedRevision = 9 };

        var first = await Execute(command);
        GivenRecorded(RecordedOperations.Single());

        Assert.That(await Execute(command), Is.EqualTo(first));
        Assert.That(first.Code, Is.EqualTo("REVISION_CONFLICT"));
        Assert.That(first.Outcome, Is.EqualTo(OperationOutcome.Rejected));
        Assert.That(user.FirstName, Is.EqualTo("Ada"));
        Assert.That(UpdatedUsers, Is.Empty);
    }

    [Test]
    public async Task ReusingOperationForDifferentArgumentsIsRejectedWithoutMutation()
    {
        var user = GivenUser();
        var command = Command();
        await Execute(command);
        GivenRecorded(RecordedOperations.Single());

        Assert.ThrowsAsync<ConflictException>(() => Execute(command with { FirstName = "Different" }));

        Assert.That(user.Revision, Is.EqualTo(2));
        Assert.That(RecordedOperations, Has.Count.EqualTo(1));
    }

    [TestCase(ProfileCommandKind.CreateStudent, ProfileKind.Student)]
    [TestCase(ProfileCommandKind.CreateTeacher, ProfileKind.Teacher)]
    [TestCase(ProfileCommandKind.CreateAdministrator, ProfileKind.Administrator)]
    public async Task RoleCreationHasAStableIdentityAndDoesNotDuplicateIt(
        ProfileCommandKind commandKind,
        ProfileKind role
    )
    {
        var user = GivenUser();

        var first = await Execute(Command(commandKind));
        GivenRole(role, user.UserId, first.TargetId);
        var second = await Execute(Command(commandKind));
        var mine = await Service.GetMyRoleAsync(role, Actor, default);

        Assert.Multiple(() =>
        {
            Assert.That(first.TargetKind, Is.EqualTo(role + "Profile"));
            Assert.That(second.TargetId, Is.EqualTo(first.TargetId));
            Assert.That(second.Code, Is.EqualTo("ALREADY_EXISTS"));
            Assert.That(AddedRoles, Is.EqualTo(new[] { (role, first.TargetId, user.UserId) }));
            Assert.That(mine.ProfileId, Is.EqualTo(first.TargetId));
            Assert.That(mine.UserId, Is.EqualTo(user.UserId));
            Assert.That(mine.Active, Is.True);
            Assert.That(OutboxMessages, Is.Empty);
        });
        Assert.That(await Service.FindRoleAsync(role, first.TargetId, default), Is.EqualTo(mine));
    }

    [Test]
    public void InvalidCommandsDoNotReachAuthenticationOrPersistence()
    {
        Assert.ThrowsAsync<ValidationException>(() => Execute(Command() with { FirstName = " " }));

        Sessions.Verify(x => x.ValidateAsync(It.IsAny<ActorContext>(), It.IsAny<CancellationToken>()), Times.Never);
        UnitOfWork.Verify(x => x.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
        VerifyCommitted(Times.Never());
    }
}
