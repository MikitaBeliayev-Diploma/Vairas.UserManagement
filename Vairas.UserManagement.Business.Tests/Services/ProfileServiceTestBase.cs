namespace Vairas.UserManagement.Business.Tests.Services;

/// <summary>
/// Builds <see cref="UserProfileService"/> with its real authorization rules and validator over mocked
/// repositories, unit of work and outgoing clients. Nothing here opens a connection.
/// </summary>
public abstract class ProfileServiceTestBase
{
    protected static readonly DateTimeOffset Start = new(2026, 11, 24, 12, 0, 0, TimeSpan.Zero);

    protected FakeTimeProvider Clock = null!;
    protected Mock<IUserProfileRepository> Users = null!;
    protected Mock<IRoleProfileRepository> Roles = null!;
    protected Mock<IProfileOperationRepository> Operations = null!;
    protected Mock<IOutboxRepository> Outbox = null!;
    protected Mock<IUnitOfWork> UnitOfWork = null!;
    protected Mock<IUnitOfWorkTransaction> Transaction = null!;
    protected Mock<IAuthSessionValidator> Sessions = null!;
    protected Mock<ISchoolAuthorityClient> Schools = null!;
    protected ProfileAccessOptions Access = null!;
    protected ActorContext Actor = null!;
    protected UserProfileService Service = null!;

    // What the service handed to the repositories, in call order.
    protected List<UserProfile> AddedUsers = null!;
    protected List<UserProfile> UpdatedUsers = null!;
    protected List<(ProfileKind Kind, Guid ProfileId, Guid UserId)> AddedRoles = null!;
    protected List<ProfileOperation> RecordedOperations = null!;
    protected List<OutboxMessage> OutboxMessages = null!;
    protected List<string> Locks = null!;

    [SetUp]
    public void CreateService()
    {
        Clock = new FakeTimeProvider(Start);
        Access = new ProfileAccessOptions();
        Actor = new(Guid.NewGuid(), Guid.NewGuid(), null, OperationChannel.Web, "unit-correlation", null);
        (AddedUsers, UpdatedUsers, AddedRoles) = ([], [], []);
        (RecordedOperations, OutboxMessages, Locks) = ([], [], []);

        Users = new();
        Users.Setup(x => x.Add(Capture.In(AddedUsers)));
        Users.Setup(x => x.Update(Capture.In(UpdatedUsers)));

        Roles = new();
        Roles
            .Setup(x => x.Add(It.IsAny<ProfileKind>(), It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<DateTimeOffset>()))
            .Callback(
                (ProfileKind kind, Guid profileId, Guid userId, DateTimeOffset _) =>
                    AddedRoles.Add((kind, profileId, userId))
            );

        Operations = new();
        Operations.Setup(x => x.Add(Capture.In(RecordedOperations)));

        Outbox = new();
        Outbox.Setup(x => x.Add(Capture.In(OutboxMessages)));

        Transaction = new();
        UnitOfWork = new();
        UnitOfWork.Setup(x => x.BeginTransactionAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Transaction.Object);
        UnitOfWork
            .Setup(x => x.LockAsync(Capture.In(Locks), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        Sessions = new();
        GivenSessionValidUntil(Start.AddMinutes(5));

        Schools = new();
        GivenSchoolReplies(confirmation => confirmation);

        Service = new(
            Users.Object,
            Roles.Object,
            Operations.Object,
            Outbox.Object,
            UnitOfWork.Object,
            new ProfileAuthorizationService(Users.Object, Sessions.Object, Schools.Object, Access, Clock),
            new ProfileCommandValidator()
        );
    }

    /// <summary>An existing user the repository finds by ID and by identity; the acting one unless told otherwise.</summary>
    protected UserProfile GivenUser(bool actor = true, UserStatus status = UserStatus.Active)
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
            CreatedAt = Start.AddDays(-1),
            UpdatedAt = Start.AddDays(-1),
        };
        GivenStored(user);
        return user;
    }

    protected void GivenStored(UserProfile user)
    {
        Users.Setup(x => x.FindByIdAsync(user.UserId, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        Users.Setup(x => x.FindByIdentityIdAsync(user.IdentityId, It.IsAny<CancellationToken>())).ReturnsAsync(user);
    }

    protected void GivenRole(ProfileKind kind, Guid userId, Guid profileId)
    {
        Roles.Setup(x => x.FindIdAsync(kind, userId, It.IsAny<CancellationToken>())).ReturnsAsync(profileId);
        Roles
            .Setup(x => x.FindAsync(kind, profileId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new RoleProfileDto(kind, profileId, userId, true));
    }

    /// <summary>The journal already holds this operation, as it does when a command is sent again.</summary>
    protected void GivenRecorded(ProfileOperation operation)
    {
        Operations
            .Setup(x => x.FindByIdAsync(operation.OperationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(operation);
    }

    protected void GivenSessionValidUntil(DateTimeOffset validUntil)
    {
        Sessions
            .Setup(x => x.ValidateAsync(It.IsAny<ActorContext>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(validUntil);
    }

    /// <summary>School confirms exactly what it was asked, for one minute; <paramref name="change"/> alters the reply.</summary>
    protected void GivenSchoolReplies(Func<SchoolAuthorityResult, SchoolAuthorityResult> change)
    {
        Schools
            .Setup(x => x.ValidateAsync(It.IsAny<SchoolAuthorityRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                (SchoolAuthorityRequest request, CancellationToken _) =>
                    change(
                        new SchoolAuthorityResult(
                            true,
                            request.ActorUserId,
                            request.TargetUserId,
                            request.SchoolId,
                            request.InvitationId,
                            request.Role,
                            request.Bootstrap,
                            "invitation:unit",
                            Clock.GetUtcNow().AddMinutes(1),
                            request.ActorUserId
                        )
                    )
            );
    }

    /// <summary>The actor is a platform operator calling from a workload that may bootstrap administrators.</summary>
    protected void GivenBootstrapOperator(string workload = "bootstrap")
    {
        Access.PlatformOperatorIdentityIds = [Actor.IdentityId];
        Access.BootstrapWorkloads = [workload];
        Actor = Actor with { Workload = workload };
    }

    /// <summary>Something else changes the state after the checks made before the transaction.</summary>
    protected void WhenTransactionBegins(Action change)
    {
        UnitOfWork
            .Setup(x => x.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .Callback(change)
            .ReturnsAsync(Transaction.Object);
    }

    /// <summary>An active acting user and a staff-role command of the given kind that School would confirm.</summary>
    protected (UserProfile User, ProfileCommand Command) GivenStaffCommand(ProfileCommandKind kind)
    {
        var user = GivenUser();
        if (kind != ProfileCommandKind.BootstrapAdministrator)
        {
            return (user, Command(kind));
        }

        GivenBootstrapOperator();
        return (user, Command(kind) with { TargetUserId = user.UserId });
    }

    protected void VerifyCommitted(Times times)
    {
        Transaction.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), times);
    }

    protected static ProfileCommand Command(ProfileCommandKind kind = ProfileCommandKind.UpdateUser)
    {
        return new()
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
    }

    /// <summary>Runs the command through the public service method that owns its kind.</summary>
    protected Task<OperationReceiptDto> Execute(ProfileCommand command)
    {
        return command.Kind switch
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
}
