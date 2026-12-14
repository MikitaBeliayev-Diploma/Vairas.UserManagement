namespace Vairas.UserManagement.Business.Tests.Services;

[TestFixture, Category("Unit")]
public sealed class ProfileCommandValidatorTests
{
    private static ProfileCommand Command =>
        new()
        {
            OperationId = Guid.NewGuid(),
            Kind = ProfileCommandKind.UpdateUser,
            FirstName = "Test",
            LastName = "User",
            ExpectedRevision = 1,
        };

    [TestCase("")]
    [TestCase(" ")]
    [TestCase("\t")]
    public void RejectsBlankNames(string name)
    {
        Assert.That(new ProfileCommandValidator().Validate(Command with { FirstName = name }).IsValid, Is.False);
    }

    [Test]
    public void RequiresRevisionAndRoleInvitation()
    {
        var validator = new ProfileCommandValidator();
        Assert.That(validator.Validate(Command with { ExpectedRevision = null }).IsValid, Is.False);
        Assert.That(validator.Validate(Command with { Kind = ProfileCommandKind.CreateTeacher }).IsValid, Is.False);
        Assert.That(
            validator
                .Validate(
                    Command with
                    {
                        Kind = ProfileCommandKind.CreateTeacher,
                        SchoolId = Guid.NewGuid(),
                        InvitationId = Guid.NewGuid(),
                    }
                )
                .IsValid,
            Is.True
        );
    }
}
