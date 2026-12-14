namespace Vairas.UserManagement.Business.Tests.Services;

[TestFixture, Category("Unit")]
public sealed class InvitationIssuerActivityTests : ProfileServiceTestBase
{
    [TestCase(ProfileCommandKind.CreateTeacher)]
    [TestCase(ProfileCommandKind.CreateAdministrator)]
    [TestCase(ProfileCommandKind.BootstrapAdministrator)]
    public void InactiveIssuerCannotCreateFirstStaffProfile(ProfileCommandKind kind)
    {
        var (_, command) = GivenStaffCommand(kind);
        var issuer = GivenUser(actor: false, status: UserStatus.Inactive);
        GivenSchoolReplies(r => r with { IssuerUserId = issuer.UserId });

        Assert.ThrowsAsync<ForbiddenException>(() => Execute(command));

        Assert.That(RecordedOperations, Is.Empty);
        Assert.That(AddedRoles, Is.Empty);
        VerifyCommitted(Times.Never());
    }

    [TestCase("missing")]
    [TestCase("empty")]
    [TestCase("unknown")]
    public void AnAllowedResponseWithoutAKnownIssuerFailsClosed(string issuer)
    {
        var (_, command) = GivenStaffCommand(ProfileCommandKind.CreateTeacher);
        GivenSchoolReplies(r =>
            r with
            {
                IssuerUserId = issuer switch
                {
                    "missing" => null,
                    "empty" => Guid.Empty,
                    _ => Guid.NewGuid(),
                },
            }
        );

        Assert.ThrowsAsync<ForbiddenException>(() => Execute(command));

        Assert.That(RecordedOperations, Is.Empty);
    }

    [Test]
    public void PrimaryIssuerActivityIsReadAfterSortedUserLocks()
    {
        var (_, command) = GivenStaffCommand(ProfileCommandKind.CreateTeacher);
        var issuer = GivenUser(actor: false);
        GivenSchoolReplies(r => r with { IssuerUserId = issuer.UserId });
        // A deactivation committed after the School response and before admission.
        WhenTransactionBegins(() => issuer.Status = UserStatus.Inactive);

        Assert.ThrowsAsync<ForbiddenException>(() => Execute(command));

        var userLocks = Locks.Skip(1).ToArray();
        Assert.That(Locks[0], Is.EqualTo($"operation:{command.OperationId:D}"));
        Assert.That(userLocks, Is.EqualTo(userLocks.Order(StringComparer.Ordinal).ToArray()));
        Assert.That(userLocks, Does.Contain($"user:{issuer.UserId:D}"));
        Assert.That(AddedRoles, Is.Empty);
        VerifyCommitted(Times.Never());
    }

    [Test]
    public async Task ActiveIssuerAllowsFirstCreationAndItsLaterDeactivationDoesNotRewriteReceipt()
    {
        var (user, command) = GivenStaffCommand(ProfileCommandKind.CreateTeacher);
        var issuer = GivenUser(actor: false);
        GivenSchoolReplies(r => r with { IssuerUserId = issuer.UserId });

        var receipt = await Execute(command);
        GivenRecorded(RecordedOperations.Single());
        GivenRole(ProfileKind.Teacher, user.UserId, receipt.TargetId);
        issuer.Status = UserStatus.Inactive;

        Assert.That(await Execute(command), Is.EqualTo(receipt));
        Assert.That(RecordedOperations, Has.Count.EqualTo(1));
        var again = await Execute(command with { OperationId = Guid.NewGuid() });
        Assert.That(again.Code, Is.EqualTo("ALREADY_EXISTS"));
    }
}
