namespace Vairas.UserManagement.Business.Tests.Services;

[TestFixture, Category("Unit")]
public sealed class ProfileAuthorizationTests : ProfileServiceTestBase
{
    [Test]
    public void MissingOrInactiveActorCannotWrite()
    {
        Assert.ThrowsAsync<ForbiddenException>(() => Execute(Command()));
        GivenUser(status: UserStatus.Inactive);
        Assert.ThrowsAsync<ForbiddenException>(() => Execute(Command(ProfileCommandKind.CreateUser)));
        Assert.That(RecordedOperations, Is.Empty);
    }

    [Test]
    public void SessionMustRemainValidForBothReadsAndWrites()
    {
        GivenUser();
        GivenSessionValidUntil(Start);
        Assert.ThrowsAsync<ServiceUnavailableException>(() => Service.GetMyAsync(Actor, default));
        Assert.ThrowsAsync<ServiceUnavailableException>(() => Execute(Command()));
        Assert.That(RecordedOperations, Is.Empty);
    }

    [Test]
    public void ActivityIsRecheckedAfterEnteringTransaction()
    {
        var user = GivenUser();
        WhenTransactionBegins(() => user.Status = UserStatus.Inactive);
        Assert.ThrowsAsync<ForbiddenException>(() => Execute(Command()));
        Assert.That(RecordedOperations, Is.Empty);
    }

    [Test]
    public async Task BootstrapRequiresAnOperatorWorkloadAndCreatesRoleForTheRequestedUser()
    {
        GivenUser();
        var target = GivenUser(actor: false);
        var command = Command(ProfileCommandKind.BootstrapAdministrator) with { TargetUserId = target.UserId };
        Assert.ThrowsAsync<ForbiddenException>(() => Execute(command));
        Access.PlatformOperatorIdentityIds = [Actor.IdentityId];
        Assert.ThrowsAsync<ForbiddenException>(() => Execute(command));
        GivenBootstrapOperator();

        var receipt = await Execute(command);

        Assert.That(AddedRoles, Is.EqualTo(new[] { (ProfileKind.Administrator, receipt.TargetId, target.UserId) }));
        Assert.That(RecordedOperations.Single().AuthorityBasis, Is.EqualTo("invitation:unit"));
    }

    [Test]
    public async Task BootstrapCannotCreateARoleForInactiveTarget()
    {
        GivenUser();
        var target = GivenUser(actor: false, status: UserStatus.Inactive);
        GivenBootstrapOperator();

        var receipt = await Execute(
            Command(ProfileCommandKind.BootstrapAdministrator) with
            {
                TargetUserId = target.UserId,
            }
        );

        Assert.That(receipt.Code, Is.EqualTo("USER_INACTIVE"));
        Assert.That(receipt.Outcome, Is.EqualTo(OperationOutcome.Rejected));
        Assert.That(AddedRoles, Is.Empty);
    }

    [TestCase("denied")]
    [TestCase("target")]
    [TestCase("school")]
    [TestCase("role")]
    [TestCase("basis")]
    [TestCase("invitation")]
    public void SchoolAuthorityMustMatchTheExactAdmission(string mismatch)
    {
        GivenUser();
        GivenSchoolReplies(r =>
            mismatch switch
            {
                "denied" => r with { Allowed = false },
                "target" => r with { TargetUserId = Guid.NewGuid() },
                "school" => r with { SchoolId = Guid.NewGuid() },
                "role" => r with { Role = ProfileKind.Student },
                "basis" => r with { AuthorityBasis = " " },
                _ => r with { InvitationId = Guid.NewGuid() },
            }
        );
        Assert.ThrowsAsync<ForbiddenException>(() => Execute(Command(ProfileCommandKind.CreateTeacher)));
        Assert.That(RecordedOperations, Is.Empty);
    }

    [Test]
    public void ExpiredSchoolDecisionCannotCreateAProfile()
    {
        GivenUser();
        GivenSchoolReplies(r => r with { ValidUntil = Start });
        Assert.ThrowsAsync<ServiceUnavailableException>(() => Execute(Command(ProfileCommandKind.CreateTeacher)));
        Assert.That(RecordedOperations, Is.Empty);
    }

    [Test]
    public void AssistantChannelCannotChangeAProfile()
    {
        GivenUser();
        Actor = Actor with { Channel = OperationChannel.MCP };
        Assert.ThrowsAsync<UnprocessableEntityException>(() => Execute(Command()));
        Assert.That(RecordedOperations, Is.Empty);
    }
}
