namespace Vairas.UserManagement.Business.Tests.Services;

[TestFixture, Category("Unit")]
public sealed class SchoolAdmissionReplayTests : ProfileServiceTestBase
{
    [TestCase(ProfileCommandKind.CreateTeacher)]
    [TestCase(ProfileCommandKind.CreateAdministrator)]
    [TestCase(ProfileCommandKind.BootstrapAdministrator)]
    public async Task CompletedCommandCannotReplayWithExpiredSchoolAdmission(ProfileCommandKind kind)
    {
        var (_, command) = GivenStaffCommand(kind);
        var receipt = await Execute(command);
        GivenRecorded(RecordedOperations.Single());
        GivenSchoolReplies(r => r with { ValidUntil = Start });

        Assert.ThrowsAsync<ServiceUnavailableException>(() => Execute(command));

        VerifyCommitted(Times.Once());
        Assert.That(RecordedOperations.Single().OperationId, Is.EqualTo(receipt.OperationId));
        GivenSchoolReplies(r => r);
        Assert.That(await Execute(command), Is.EqualTo(receipt));
    }

    [Test]
    public async Task AdmissionExpiringWhileWaitingForTransactionCannotReplay()
    {
        var (_, command) = GivenStaffCommand(ProfileCommandKind.CreateTeacher);
        var receipt = await Execute(command);
        GivenRecorded(RecordedOperations.Single());
        WhenTransactionBegins(() => Clock.Advance(TimeSpan.FromMinutes(1)));

        Assert.ThrowsAsync<ServiceUnavailableException>(() => Execute(command));

        Assert.That(RecordedOperations.Single().OperationId, Is.EqualTo(receipt.OperationId));
        VerifyCommitted(Times.Once());
    }
}
