using Vairas.UserManagement.Business.Dtos;
using Vairas.UserManagement.Business.Models;
using Vairas.UserManagement.Business.Options;
using Vairas.UserManagement.Business.Services;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Tests;

// Ports only: these tests do not construct a DbContext, HTTP client, or database fixture.
internal sealed class ProfileServiceFixture
{
    public readonly TestClock Clock = new();
    public readonly MemoryProfileStore Store = new();
    public readonly SessionStub Sessions = new();
    public readonly SchoolStub Schools;
    public readonly ProfileAccessOptions Access = new();
    public ActorContext Actor = new(
        Guid.NewGuid(),
        Guid.NewGuid(),
        null,
        OperationChannel.Web,
        "unit-correlation",
        null
    );
    public UserProfileService Service { get; }

    public ProfileServiceFixture()
    {
        Schools = new(Clock);
        Sessions.ValidUntil = Clock.Now.AddMinutes(5);
        Service = new(
            Store,
            Store,
            Store,
            Store,
            Store,
            new ProfileAuthorizationService(Store, Sessions, Schools, Access, Clock),
            new ProfileCommandValidator()
        );
    }

    public UserProfile AddUser(bool actor = true, UserStatus status = UserStatus.Active)
    {
        var user = new UserProfile
        {
            UserId = Guid.NewGuid(),
            IdentityId = actor ? Actor.IdentityId : Guid.NewGuid(),
            FirstName = "Ada",
            LastName = "Lovelace",
            EmailAddress = "ada@example.test",
            PhoneNumber = "+123456789",
            Status = status,
            CreatedAt = Clock.Now.AddDays(-1),
            UpdatedAt = Clock.Now.AddDays(-1),
        };
        Store.Add(user);
        return user;
    }

    public ProfileCommand Command(ProfileCommandKind kind = ProfileCommandKind.UpdateUser) =>
        new()
        {
            OperationId = Guid.NewGuid(),
            Kind = kind,
            FirstName = kind is ProfileCommandKind.CreateUser or ProfileCommandKind.UpdateUser ? "Grace" : null,
            LastName = kind is ProfileCommandKind.CreateUser or ProfileCommandKind.UpdateUser ? "Hopper" : null,
            ExpectedRevision = kind is ProfileCommandKind.UpdateUser or ProfileCommandKind.Deactivate ? 1 : null,
            SchoolId = kind
                is ProfileCommandKind.CreateTeacher
                    or ProfileCommandKind.CreateAdministrator
                    or ProfileCommandKind.BootstrapAdministrator
                ? Guid.NewGuid()
                : null,
            InvitationId = kind is ProfileCommandKind.CreateTeacher or ProfileCommandKind.CreateAdministrator
                ? Guid.NewGuid()
                : null,
        };

    /// <summary>Runs the command through the public service method that owns its kind.</summary>
    public Task<OperationReceiptDto> Execute(ProfileCommand command) =>
        command.Kind switch
        {
            ProfileCommandKind.CreateUser => Service.CreateUserAsync(
                new()
                {
                    OperationId = command.OperationId,
                    FirstName = command.FirstName,
                    LastName = command.LastName,
                    EmailAddress = command.EmailAddress,
                    PhoneNumber = command.PhoneNumber,
                    ExpectedRevision = command.ExpectedRevision,
                },
                Actor,
                default
            ),
            ProfileCommandKind.UpdateUser => Service.UpdateUserAsync(
                new()
                {
                    OperationId = command.OperationId,
                    FirstName = command.FirstName,
                    LastName = command.LastName,
                    EmailAddress = command.EmailAddress,
                    PhoneNumber = command.PhoneNumber,
                    ExpectedRevision = command.ExpectedRevision,
                },
                Actor,
                default
            ),
            ProfileCommandKind.Deactivate => Service.DeactivateUserAsync(
                new()
                {
                    OperationId = command.OperationId,
                    TargetUserId = command.TargetUserId!.Value,
                    ExpectedRevision = command.ExpectedRevision,
                    Reason = command.Reason,
                },
                Actor,
                default
            ),
            ProfileCommandKind.BootstrapAdministrator => Service.BootstrapAdministratorAsync(
                new()
                {
                    OperationId = command.OperationId,
                    TargetUserId = command.TargetUserId!.Value,
                    SchoolId = command.SchoolId!.Value,
                },
                Actor,
                default
            ),
            _ => Service.CreateRoleProfileAsync(
                new()
                {
                    OperationId = command.OperationId,
                    Role = command.Kind switch
                    {
                        ProfileCommandKind.CreateStudent => ProfileKind.Student,
                        ProfileCommandKind.CreateTeacher => ProfileKind.Teacher,
                        _ => ProfileKind.Administrator,
                    },
                    SchoolId = command.SchoolId,
                    InvitationId = command.InvitationId,
                },
                Actor,
                default
            ),
        };
}
