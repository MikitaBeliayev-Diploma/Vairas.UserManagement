using FluentValidation;
using Vairas.UserManagement.Business.Exceptions;
using Vairas.UserManagement.Business.Models;
using Vairas.UserManagement.Business.Requests;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Business.Services;

/// <summary>
/// Steps every profile command goes through: admission, authority, locks, idempotent replay and the operation journal.
/// The order of the steps decides which error a caller sees first and must not change.
/// </summary>
public sealed partial class ProfilesService
{
    private delegate Task<CommandOutcome> ProfileOperationHandler(ProfileCommandContext context, CancellationToken ct);

    private async Task<OperationReceipt> RunAsync(
        ProfileCommand command,
        ActorContext actor,
        ProfileOperationHandler apply,
        CancellationToken ct
    )
    {
        await validator.ValidateAndThrowAsync(command, ct);
        var validUntil = await sessions.ValidateAsync(actor, ct);
        var preliminaryActor = await FindPermittedActorAsync(command, actor, ct);
        EnsurePrivileges(command, actor);
        var fingerprint = CommandFingerprint.Compute(command, actor);
        await FindRecordedAsync(command.OperationId, fingerprint, ct);
        var authority = await ResolveAuthorityAsync(command, actor, preliminaryActor, ct);
        RefuseAssistantWrites(actor);

        await using var tx = await unitOfWork.BeginTransactionAsync(ct);
        await LockAsync(command, actor, preliminaryActor, authority, ct);
        var currentActor = await FindPermittedActorAsync(command, actor, ct);
        var instant = EnsureStillValid(validUntil, authority);

        var operation = await FindRecordedAsync(command.OperationId, fingerprint, ct);
        if (operation is null)
        {
            var context = await CreateContextAsync(command, actor, currentActor, authority, instant, ct);
            var outcome = RejectStaleTarget(context) ?? await apply(context, ct);
            operation = CreateOperation(context, fingerprint, outcome);
            operations.Add(operation);
            await unitOfWork.SaveChangesAsync(ct);
        }

        await tx.CommitAsync(ct);
        return Receipt(operation);
    }

    /// <summary>The caller's own profile. Only creating a profile is open to an identity that has none yet.</summary>
    private async Task<UserProfile?> FindPermittedActorAsync(
        ProfileCommand command,
        ActorContext actor,
        CancellationToken ct
    )
    {
        var profile = await users.FindByIdentityIdAsync(actor.IdentityId, ct);
        if (profile is not null)
        {
            EnsureActive(profile);
        }

        if (command.Kind != ProfileCommandKind.CreateUser && profile is null)
        {
            throw ServiceErrors.Forbidden();
        }

        return profile;
    }

    private void EnsurePrivileges(ProfileCommand command, ActorContext actor)
    {
        if (IsPrivileged(command.Kind) && !access.PlatformOperatorIdentityIds.Contains(actor.IdentityId))
        {
            throw ServiceErrors.Forbidden();
        }

        if (
            command.Kind == ProfileCommandKind.BootstrapAdministrator
            && (actor.Workload is null || !access.BootstrapWorkloads.Contains(actor.Workload, StringComparer.Ordinal))
        )
        {
            throw ServiceErrors.Forbidden();
        }
    }

    private static bool IsPrivileged(ProfileCommandKind kind) =>
        kind is ProfileCommandKind.Deactivate or ProfileCommandKind.BootstrapAdministrator;

    /// <summary>The recorded operation with this ID, if any. The same ID with different arguments is a conflict.</summary>
    private async Task<ProfileOperation?> FindRecordedAsync(Guid operationId, string fingerprint, CancellationToken ct)
    {
        var operation = await operations.FindByIdAsync(operationId, ct);
        if (operation is not null && operation.RequestFingerprint != fingerprint)
        {
            throw new ConflictException("IDEMPOTENCY_KEY_REUSED", "The operation ID is already in use.");
        }

        return operation;
    }

    private async Task<CommandAuthority> ResolveAuthorityAsync(
        ProfileCommand command,
        ActorContext actor,
        UserProfile? preliminaryActor,
        CancellationToken ct
    )
    {
        if (StaffRoleOf(command.Kind) is ProfileKind role)
        {
            return await RequestSchoolAuthorityAsync(command, role, preliminaryActor!, ct);
        }

        return IsPrivileged(command.Kind)
            ? new($"platform-operator:{actor.IdentityId:D}", null)
            : new($"self:{actor.IdentityId:D}", null);
    }

    private static ProfileKind? StaffRoleOf(ProfileCommandKind kind) =>
        kind switch
        {
            ProfileCommandKind.CreateTeacher => ProfileKind.Teacher,
            ProfileCommandKind.CreateAdministrator or ProfileCommandKind.BootstrapAdministrator =>
                ProfileKind.Administrator,
            _ => null,
        };

    /// <summary>Staff roles need School to confirm the invitation or bootstrap for exactly this request.</summary>
    private async Task<CommandAuthority> RequestSchoolAuthorityAsync(
        ProfileCommand command,
        ProfileKind role,
        UserProfile actorProfile,
        CancellationToken ct
    )
    {
        var request = new SchoolAuthorityRequest(
            actorProfile.UserId,
            command.TargetUserId ?? actorProfile.UserId,
            command.SchoolId!.Value,
            command.InvitationId,
            role,
            command.Kind == ProfileCommandKind.BootstrapAdministrator
        );
        var authority = await schools.ValidateAsync(request, ct);
        if (
            !authority.Allowed
            || authority.ActorUserId != request.ActorUserId
            || authority.TargetUserId != request.TargetUserId
            || authority.SchoolId != request.SchoolId
            || authority.InvitationId != request.InvitationId
            || authority.Role != request.Role
            || authority.Bootstrap != request.Bootstrap
            || string.IsNullOrWhiteSpace(authority.AuthorityBasis)
            || authority.AuthorityBasis.Length > 250
        )
        {
            throw ServiceErrors.Forbidden();
        }

        return new(authority.AuthorityBasis, authority);
    }

    /// <summary>The assistant has no tool that changes a profile; a write on the delegated channel is refused before any effect.</summary>
    private static void RefuseAssistantWrites(ActorContext actor)
    {
        if (actor.Channel == OperationChannel.MCP)
        {
            throw new UnprocessableEntityException(
                "ASSISTANT_WRITE_NOT_SUPPORTED",
                "Profile changes are not available through the assistant."
            );
        }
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

    /// <summary>
    /// The session and the School admission must still be valid after waiting for locks,
    /// before either a replay or a new mutation. A saved receipt does not replace a fresh admission.
    /// </summary>
    private DateTimeOffset EnsureStillValid(DateTimeOffset sessionValidUntil, CommandAuthority authority)
    {
        if (sessionValidUntil <= clock.GetUtcNow())
        {
            throw ServiceErrors.Dependency();
        }

        var instant = clock.GetUtcNow();
        if (authority.School is not null && authority.School.ValidUntil <= instant)
        {
            throw ServiceErrors.Dependency();
        }

        return instant;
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
            return Rejected(context, "NOT_FOUND");
        }

        if (command.ExpectedRevision.HasValue && command.ExpectedRevision != context.User?.Revision)
        {
            return Rejected(context, "REVISION_CONFLICT");
        }

        return null;
    }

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
