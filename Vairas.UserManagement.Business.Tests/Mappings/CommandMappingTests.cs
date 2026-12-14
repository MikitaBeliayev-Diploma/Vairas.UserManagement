namespace Vairas.UserManagement.Business.Tests.Mappings;

[TestFixture, Category("Unit")]
public sealed class CommandMappingTests
{
    // Stored fingerprints and journal entries are built from the canonical command.
    // Each public command must map to exactly the canonical form it had before it got its own type.
    [Test]
    public void TypedCommandsMapToTheirCanonicalForm()
    {
        var (operation, user, school) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var personal = new ProfileCommand
        {
            OperationId = operation,
            Kind = ProfileCommandKind.CreateUser,
            FirstName = "Test",
            LastName = "User",
            EmailAddress = "test@example.test",
            PhoneNumber = "+100",
            ExpectedRevision = 3,
        };
        Assert.That(
            new CreateUserCommand
            {
                OperationId = operation,
                FirstName = "Test",
                LastName = "User",
                EmailAddress = "test@example.test",
                PhoneNumber = "+100",
                ExpectedRevision = 3,
            }.ToProfileCommand(),
            Is.EqualTo(personal)
        );
        Assert.That(
            new UpdateUserCommand
            {
                OperationId = operation,
                FirstName = "Test",
                LastName = "User",
                EmailAddress = "test@example.test",
                PhoneNumber = "+100",
                ExpectedRevision = 3,
            }.ToProfileCommand(),
            Is.EqualTo(personal with { Kind = ProfileCommandKind.UpdateUser })
        );
        Assert.That(
            new DeactivateUserCommand
            {
                OperationId = operation,
                TargetUserId = user,
                ExpectedRevision = 3,
                Reason = "Left",
            }.ToProfileCommand(),
            Is.EqualTo(
                new ProfileCommand
                {
                    OperationId = operation,
                    Kind = ProfileCommandKind.Deactivate,
                    TargetUserId = user,
                    ExpectedRevision = 3,
                    Reason = "Left",
                }
            )
        );
        Assert.That(
            new BootstrapAdministratorCommand
            {
                OperationId = operation,
                TargetUserId = user,
                SchoolId = school,
            }.ToProfileCommand(),
            Is.EqualTo(
                new ProfileCommand
                {
                    OperationId = operation,
                    Kind = ProfileCommandKind.BootstrapAdministrator,
                    TargetUserId = user,
                    SchoolId = school,
                }
            )
        );
    }

    [TestCase(ProfileKind.Student, ProfileCommandKind.CreateStudent)]
    [TestCase(ProfileKind.Teacher, ProfileCommandKind.CreateTeacher)]
    [TestCase(ProfileKind.Administrator, ProfileCommandKind.CreateAdministrator)]
    public void RoleProfileCommandMapsRoleToItsCanonicalKind(ProfileKind role, ProfileCommandKind kind)
    {
        var (operation, school, invitation) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        Assert.That(
            new CreateRoleProfileCommand
            {
                OperationId = operation,
                Role = role,
                SchoolId = school,
                InvitationId = invitation,
            }.ToProfileCommand(),
            Is.EqualTo(
                new ProfileCommand
                {
                    OperationId = operation,
                    Kind = kind,
                    SchoolId = school,
                    InvitationId = invitation,
                }
            )
        );
    }
}
