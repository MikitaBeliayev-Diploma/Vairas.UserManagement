using Vairas.UserManagement.Business.Interfaces;
using Vairas.UserManagement.Business.Models;
using Vairas.UserManagement.Business.Options;
using Vairas.UserManagement.Business.Requests;
using Vairas.UserManagement.Domain.Constants;
using Vairas.UserManagement.Domain.Entities;
using Vairas.UserManagement.Domain.Exceptions;
using Vairas.UserManagement.Domain.Metadata;

namespace Vairas.UserManagement.Business.Services;

public sealed class ProfileAuthorizationService(
    IUserProfileRepository users,
    IAuthSessionValidator sessions,
    ISchoolAuthorityClient schools,
    ProfileAccessOptions access,
    TimeProvider clock
) : IProfileAuthorizationService
{
    public Task<DateTimeOffset> ValidateSessionAsync(ActorContext actor, CancellationToken ct) =>
        sessions.ValidateAsync(actor, ct);

    public void EnsureSessionStillValid(DateTimeOffset sessionValidUntil)
    {
        if (sessionValidUntil <= clock.GetUtcNow())
        {
            throw new ServiceUnavailableException(
                ErrorCodes.DependencyUnavailable,
                ErrorMessages.DependencyUnavailable
            );
        }
    }

    public void EnsureActive(UserProfile user)
    {
        if (!user.IsActive)
        {
            throw new ForbiddenException(ErrorCodes.AccessDenied, ErrorMessages.AccessDenied);
        }
    }

    public async Task<UserProfile?> FindPermittedActorAsync(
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
            throw new ForbiddenException(ErrorCodes.AccessDenied, ErrorMessages.AccessDenied);
        }

        return profile;
    }

    public void EnsurePrivileges(ProfileCommand command, ActorContext actor)
    {
        if (IsPrivileged(command.Kind) && !access.PlatformOperatorIdentityIds.Contains(actor.IdentityId))
        {
            throw new ForbiddenException(ErrorCodes.AccessDenied, ErrorMessages.AccessDenied);
        }

        if (
            command.Kind == ProfileCommandKind.BootstrapAdministrator
            && (actor.Workload is null || !access.BootstrapWorkloads.Contains(actor.Workload, StringComparer.Ordinal))
        )
        {
            throw new ForbiddenException(ErrorCodes.AccessDenied, ErrorMessages.AccessDenied);
        }
    }

    public async Task<CommandAuthority> ResolveAuthorityAsync(
        ProfileCommand command,
        ActorContext actor,
        UserProfile? actorProfile,
        CancellationToken ct
    )
    {
        if (StaffRoleOf(command.Kind) is ProfileKind role)
        {
            return await RequestSchoolAuthorityAsync(command, role, actorProfile!, ct);
        }

        return IsPrivileged(command.Kind)
            ? new($"platform-operator:{actor.IdentityId:D}", null)
            : new($"self:{actor.IdentityId:D}", null);
    }

    /// <summary>The assistant has no tool that changes a profile; a write on its channel is refused before any effect.</summary>
    public void RefuseAssistantWrites(ActorContext actor)
    {
        if (actor.Channel == OperationChannel.MCP)
        {
            throw new UnprocessableEntityException(
                ErrorCodes.AssistantWriteNotSupported,
                ErrorMessages.AssistantWriteNotSupported
            );
        }
    }

    /// <summary>
    /// The session and the School admission must still be valid after waiting for locks,
    /// before either a replay or a new mutation. A saved receipt does not replace a fresh admission.
    /// </summary>
    public DateTimeOffset EnsureStillValid(DateTimeOffset sessionValidUntil, CommandAuthority authority)
    {
        EnsureSessionStillValid(sessionValidUntil);
        var instant = clock.GetUtcNow();
        if (authority.School is not null && authority.School.ValidUntil <= instant)
        {
            throw new ServiceUnavailableException(
                ErrorCodes.DependencyUnavailable,
                ErrorMessages.DependencyUnavailable
            );
        }

        return instant;
    }

    /// <summary>
    /// School validates its local invitation basis before the transaction. User Management owns the issuer's
    /// primary activity and serializes it with deactivation using the same user lock before first creation.
    /// </summary>
    public async Task EnsureIssuerActiveAsync(CommandAuthority authority, CancellationToken ct)
    {
        if (authority.School is null)
        {
            return;
        }

        var issuer =
            authority.School.IssuerUserId is Guid issuerId && issuerId != Guid.Empty
                ? await users.FindByIdAsync(issuerId, ct)
                : null;
        if (issuer is null)
        {
            throw new ForbiddenException(ErrorCodes.AccessDenied, ErrorMessages.AccessDenied);
        }

        EnsureActive(issuer);
    }

    private static bool IsPrivileged(ProfileCommandKind kind) =>
        kind is ProfileCommandKind.Deactivate or ProfileCommandKind.BootstrapAdministrator;

    private static ProfileKind? StaffRoleOf(ProfileCommandKind kind) =>
        kind switch
        {
            ProfileCommandKind.CreateTeacher => ProfileKind.Teacher,
            ProfileCommandKind.CreateAdministrator or ProfileCommandKind.BootstrapAdministrator =>
                ProfileKind.Administrator,
            _ => null,
        };

    /// <summary>School must confirm the invitation or bootstrap for exactly this request, field by field.</summary>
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
            || authority.AuthorityBasis.Length > ProfileOperationMetadata.AuthorityBasisMaxLength
        )
        {
            throw new ForbiddenException(ErrorCodes.AccessDenied, ErrorMessages.AccessDenied);
        }

        return new(authority.AuthorityBasis, authority);
    }
}
