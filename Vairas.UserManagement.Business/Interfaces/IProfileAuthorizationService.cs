using Vairas.UserManagement.Business.Models;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Business.Interfaces;

/// <summary>Decides whether an actor may read or change profiles. Every refusal is thrown as an exception.</summary>
public interface IProfileAuthorizationService
{
    /// <summary>Confirms the actor's session with Authentication and returns the moment it stops being valid.</summary>
    Task<DateTimeOffset> ValidateSessionAsync(ActorContext actor, CancellationToken ct);

    void EnsureSessionStillValid(DateTimeOffset sessionValidUntil);

    void EnsureActive(UserProfile user);

    /// <summary>The actor's own active profile. Only creating a profile is open to an identity that has none yet.</summary>
    Task<UserProfile?> FindPermittedActorAsync(ProfileCommand command, ActorContext actor, CancellationToken ct);

    /// <summary>Deactivation and bootstrap belong to platform operators; bootstrap also to an allowed workload.</summary>
    void EnsurePrivileges(ProfileCommand command, ActorContext actor);

    /// <summary>The basis on which the actor may run the command. Staff roles need a confirmation from School.</summary>
    Task<CommandAuthority> ResolveAuthorityAsync(
        ProfileCommand command,
        ActorContext actor,
        UserProfile? actorProfile,
        CancellationToken ct
    );

    void RefuseAssistantWrites(ActorContext actor);

    /// <summary>
    /// Rechecks, after the locks are held, that the session and the School admission have not expired.
    /// Returns the moment the command is considered to happen.
    /// </summary>
    DateTimeOffset EnsureStillValid(DateTimeOffset sessionValidUntil, CommandAuthority authority);

    /// <summary>The user who issued the invitation behind a School admission must still be active.</summary>
    Task EnsureIssuerActiveAsync(CommandAuthority authority, CancellationToken ct);
}
