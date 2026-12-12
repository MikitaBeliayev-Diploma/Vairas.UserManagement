using FluentValidation;
using Vairas.UserManagement.Business.Commands;
using Vairas.UserManagement.Business.Constants;
using Vairas.UserManagement.Business.Events;
using Vairas.UserManagement.Business.Interfaces;
using Vairas.UserManagement.Business.Models;
using Vairas.UserManagement.Business.Requests;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Business.Services;

/// <summary>
/// Reads profiles and runs the commands that change them. Every command goes through <see cref="RunAsync"/>,
/// which admits the actor, takes the locks, answers replays and records the outcome in the operation journal.
/// </summary>
public sealed class UserProfileService(
    IUserProfileRepository users,
    IRoleProfileRepository roles,
    IProfileOperationRepository operations,
    IOutboxRepository outbox,
    IUnitOfWork unitOfWork,
    IProfileAuthorizationService authorization,
    IValidator<ProfileCommand> validator
) : IUserProfileService
{
    private const int MaxNamesPerRequest = 500;

    /// <summary>What one command changes once it is admitted and its locks are held.</summary>
    private delegate Task<CommandOutcome> ProfileOperationHandler(ProfileCommandContext context, CancellationToken ct);

    public async Task<UserProfileResult> GetMyAsync(ActorContext actor, CancellationToken ct)
    {
        var sessionValidUntil = await authorization.ValidateSessionAsync(actor, ct);
        var user = await users.FindByIdentityIdAsync(actor.IdentityId, ct) ?? throw BusinessErrors.Missing();
        authorization.EnsureActive(user);
        var result = new UserProfileResult(
            user.UserId,
            user.FirstName,
            user.LastName,
            user.EmailAddress,
            user.PhoneNumber,
            user.Status,
            user.Revision,
            user.CreatedAt,
            user.UpdatedAt,
            await roles.FindIdAsync(ProfileKind.Student, user.UserId, ct),
            await roles.FindIdAsync(ProfileKind.Teacher, user.UserId, ct),
            await roles.FindIdAsync(ProfileKind.Administrator, user.UserId, ct)
        );
        authorization.EnsureSessionStillValid(sessionValidUntil);
        return result;
    }

    public async Task<RoleProfileResult> GetMyRoleAsync(ProfileKind kind, ActorContext actor, CancellationToken ct)
    {
        var user = await GetMyAsync(actor, ct);
        var id = kind switch
        {
            ProfileKind.Student => user.StudentId,
            ProfileKind.Teacher => user.TeacherId,
            ProfileKind.Administrator => user.AdministratorId,
            _ => throw BusinessErrors.Missing(),
        };
        return id.HasValue ? new(kind, id.Value, user.UserId, true) : throw BusinessErrors.Missing();
    }

    public Task<UserProfile?> FindUserAsync(Guid userId, CancellationToken ct) => users.FindByIdAsync(userId, ct);

    public async Task<RoleProfileResult> FindRoleAsync(ProfileKind kind, Guid profileId, CancellationToken ct) =>
        await roles.FindAsync(kind, profileId, ct) ?? throw BusinessErrors.Missing();

    public async Task<UserRoleProfilesResult> FindRoleProfilesAsync(Guid userId, CancellationToken ct)
    {
        var user = await users.FindByIdAsync(userId, ct) ?? throw BusinessErrors.Missing();
        return new(
            user.UserId,
            user.Status,
            user.Revision,
            await roles.FindIdAsync(ProfileKind.Student, userId, ct),
            await roles.FindIdAsync(ProfileKind.Teacher, userId, ct),
            await roles.FindIdAsync(ProfileKind.Administrator, userId, ct)
        );
    }

    public Task<IReadOnlyList<PersonName>> FindNamesAsync(UserNamesRequest request, CancellationToken ct)
    {
        var ids = request?.UserIds;
        if (
            ids is null
            || ids.Length is 0 or > MaxNamesPerRequest
            || ids.Any(x => x == Guid.Empty)
            || ids.Distinct().Count() != ids.Length
        )
        {
            throw BusinessErrors.Invalid();
        }

        return users.FindNamesAsync(ids, ct);
    }

    public Task<OperationReceipt> CreateUserAsync(
        CreateUserCommand command,
        ActorContext actor,
        CancellationToken ct
    ) => RunAsync(command.ToProfileCommand(), actor, ApplyCreateUser, ct);

    public Task<OperationReceipt> UpdateUserAsync(
        UpdateUserCommand command,
        ActorContext actor,
        CancellationToken ct
    ) => RunAsync(command.ToProfileCommand(), actor, ApplyUpdateUser, ct);

    public Task<OperationReceipt> DeactivateUserAsync(
        DeactivateUserCommand command,
        ActorContext actor,
        CancellationToken ct
    ) => RunAsync(command.ToProfileCommand(), actor, ApplyDeactivateUser, ct);

    public Task<OperationReceipt> CreateRoleProfileAsync(
        CreateRoleProfileCommand command,
        ActorContext actor,
        CancellationToken ct
    ) => RunAsync(command.ToProfileCommand(), actor, ApplyCreateRoleProfileAsync, ct);

    public Task<OperationReceipt> BootstrapAdministratorAsync(
        BootstrapAdministratorCommand command,
        ActorContext actor,
        CancellationToken ct
    ) => RunAsync(command.ToProfileCommand(), actor, ApplyCreateRoleProfileAsync, ct);

    /// <summary>
    /// The steps shared by every command. Their order decides which error a caller sees first and must not change:
    /// the checks before the transaction are repeated after the locks are held, because the state may have moved.
    /// </summary>
    private async Task<OperationReceipt> RunAsync(
        ProfileCommand command,
        ActorContext actor,
        ProfileOperationHandler apply,
        CancellationToken ct
    )
    {
        await validator.ValidateAndThrowAsync(command, ct);
        var sessionValidUntil = await authorization.ValidateSessionAsync(actor, ct);
        var preliminaryActor = await authorization.FindPermittedActorAsync(command, actor, ct);
        authorization.EnsurePrivileges(command, actor);
        var fingerprint = CommandFingerprint.Compute(command, actor);
        await FindRecordedAsync(command.OperationId, fingerprint, ct);
        var authority = await authorization.ResolveAuthorityAsync(command, actor, preliminaryActor, ct);
        authorization.RefuseAssistantWrites(actor);

        await using var transaction = await unitOfWork.BeginTransactionAsync(ct);
        await LockAsync(command, actor, preliminaryActor, authority, ct);
        var currentActor = await authorization.FindPermittedActorAsync(command, actor, ct);
        var instant = authorization.EnsureStillValid(sessionValidUntil, authority);

        var operation = await FindRecordedAsync(command.OperationId, fingerprint, ct);
        if (operation is null)
        {
            var context = await CreateContextAsync(command, actor, currentActor, authority, instant, ct);
            var outcome = RejectStaleTarget(context) ?? await apply(context, ct);
            operation = CreateOperation(context, fingerprint, outcome);
            operations.Add(operation);
            await unitOfWork.SaveChangesAsync(ct);
        }

        await transaction.CommitAsync(ct);
        return Receipt(operation);
    }

    /// <summary>The recorded operation with this ID, if any. The same ID with different arguments is a conflict.</summary>
    private async Task<ProfileOperation?> FindRecordedAsync(Guid operationId, string fingerprint, CancellationToken ct)
    {
        var operation = await operations.FindByIdAsync(operationId, ct);
        if (operation is not null && operation.RequestFingerprint != fingerprint)
        {
            throw BusinessErrors.IdempotencyKeyReused();
        }

        return operation;
    }

    /// <summary>Locks the operation first, then every involved identity and user in one fixed order.</summary>
    private async Task LockAsync(
        ProfileCommand command,
        ActorContext actor,
        UserProfile? preliminaryActor,
        CommandAuthority authority,
        CancellationToken ct
    )
    {
        await unitOfWork.LockAsync($"operation:{command.OperationId:D}", ct);
        var keys = new List<string> { $"identity:{actor.IdentityId:D}" };
        if (preliminaryActor is not null)
        {
            keys.Add($"user:{preliminaryActor.UserId:D}");
        }

        if (command.TargetUserId.HasValue)
        {
            keys.Add($"user:{command.TargetUserId:D}");
        }

        if (authority.School?.IssuerUserId is Guid issuerUserId && issuerUserId != Guid.Empty)
        {
            keys.Add($"user:{issuerUserId:D}");
        }

        foreach (var key in keys.Distinct().Order(StringComparer.Ordinal))
        {
            await unitOfWork.LockAsync(key, ct);
        }
    }

    private async Task<ProfileCommandContext> CreateContextAsync(
        ProfileCommand command,
        ActorContext actor,
        UserProfile? currentActor,
        CommandAuthority authority,
        DateTimeOffset instant,
        CancellationToken ct
    )
    {
        // PostgreSQL timestamptz stores microseconds. First response and replay must agree exactly.
        var now = instant.AddTicks(-(instant.Ticks % 10));
        var user = command.TargetUserId.HasValue
            ? await users.FindByIdAsync(command.TargetUserId.Value, ct)
            : currentActor;
        var userId = user?.UserId
            ?? (command.Kind == ProfileCommandKind.CreateUser ? Guid.NewGuid() : command.TargetUserId!.Value);
        return new(command, actor, currentActor, user, userId, authority, now);
    }

    /// <summary>Rejections shared by every operation on an existing user: it is gone or its revision moved on.</summary>
    private static CommandOutcome? RejectStaleTarget(ProfileCommandContext context)
    {
        var command = context.Command;
        if (command.Kind != ProfileCommandKind.CreateUser && context.User is null)
        {
            return Rejected(context, OutcomeCodes.NotFound);
        }

        if (command.ExpectedRevision.HasValue && command.ExpectedRevision != context.User?.Revision)
        {
            return Rejected(context, OutcomeCodes.RevisionConflict);
        }

        return null;
    }

    private Task<CommandOutcome> ApplyCreateUser(ProfileCommandContext context, CancellationToken ct)
    {
        if (context.User is not null)
        {
            return Task.FromResult(Rejected(context, OutcomeCodes.ProfileExists));
        }

        var command = context.Command;
        users.Add(
            new UserProfile
            {
                UserId = context.UserId,
                IdentityId = context.Actor.IdentityId,
                FirstName = command.FirstName!,
                LastName = command.LastName!,
                EmailAddress = command.EmailAddress,
                PhoneNumber = command.PhoneNumber,
                CreatedAt = context.Now,
                UpdatedAt = context.Now,
            }
        );
        return Task.FromResult(Applied(context, resultingRevision: 1));
    }

    private Task<CommandOutcome> ApplyUpdateUser(ProfileCommandContext context, CancellationToken ct)
    {
        var command = context.Command;
        var user = context.User!;
        user.ChangePersonalInformation(
            command.FirstName!,
            command.LastName!,
            command.EmailAddress,
            command.PhoneNumber,
            context.Now
        );
        users.Update(user);
        return Task.FromResult(Applied(context, user.Revision));
    }

    private Task<CommandOutcome> ApplyDeactivateUser(ProfileCommandContext context, CancellationToken ct)
    {
        var user = context.User!;
        if (!user.Deactivate(context.Now))
        {
            return Task.FromResult(Applied(context, user.Revision, OutcomeCodes.AlreadyInactive));
        }

        users.Update(user);
        outbox.Add(UserDeactivatedEventFactory.Create(user, context.Command.OperationId, context.Actor, context.Now));
        return Task.FromResult(Applied(context, user.Revision));
    }

    /// <summary>Creates the student, teacher or administrator profile of a user, or reuses the one that exists.</summary>
    private async Task<CommandOutcome> ApplyCreateRoleProfileAsync(ProfileCommandContext context, CancellationToken ct)
    {
        if (!context.User!.IsActive)
        {
            return Rejected(context, OutcomeCodes.UserInactive);
        }

        var kind = context.Command.Kind switch
        {
            ProfileCommandKind.CreateStudent => ProfileKind.Student,
            ProfileCommandKind.CreateTeacher => ProfileKind.Teacher,
            _ => ProfileKind.Administrator,
        };
        var targetKind = TargetKinds.RoleProfile(kind);
        var existingId = await roles.FindIdAsync(kind, context.UserId, ct);
        if (existingId.HasValue)
        {
            return new(OperationOutcome.Applied, OutcomeCodes.AlreadyExists, targetKind, existingId.Value, null);
        }

        await authorization.EnsureIssuerActiveAsync(context.Authority, ct);
        var profileId = Guid.NewGuid();
        roles.Add(kind, profileId, context.UserId, context.Now);
        return new(OperationOutcome.Applied, OutcomeCodes.Applied, targetKind, profileId, null);
    }

    private static CommandOutcome Applied(
        ProfileCommandContext context,
        long? resultingRevision,
        string code = OutcomeCodes.Applied
    ) => new(OperationOutcome.Applied, code, TargetKinds.UserProfile, context.UserId, resultingRevision);

    private static CommandOutcome Rejected(ProfileCommandContext context, string code) =>
        new(OperationOutcome.Rejected, code, TargetKinds.UserProfile, context.UserId, null);

    private static ProfileOperation CreateOperation(
        ProfileCommandContext context,
        string fingerprint,
        CommandOutcome outcome
    ) =>
        new()
        {
            OperationId = context.Command.OperationId,
            ActorUserId = context.CurrentActor?.UserId ?? context.UserId,
            ActorService = context.Actor.Workload,
            RequestingSchoolId = context.Command.SchoolId,
            AuthorityBasis = context.Authority.Basis,
            Channel = context.Actor.Channel,
            CommandName = context.Command.Kind.ToString(),
            TargetKind = outcome.TargetKind,
            TargetId = outcome.TargetId,
            ExpectedRevision = context.Command.ExpectedRevision,
            ResultingRevision = outcome.ResultingRevision,
            RequestFingerprint = fingerprint,
            Outcome = outcome.Outcome,
            OutcomeCode = outcome.Code,
            RecordedAt = context.Now,
            Reason = context.Command.Reason,
        };

    private static OperationReceipt Receipt(ProfileOperation operation) =>
        new(
            operation.OperationId,
            operation.Outcome,
            operation.OutcomeCode,
            operation.TargetKind,
            operation.TargetId,
            operation.ResultingRevision,
            operation.RecordedAt
        );
}
