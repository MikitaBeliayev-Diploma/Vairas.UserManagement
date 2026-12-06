using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Business.Models;

/// <summary>State shared by every profile operation once the command is admitted and its locks are held.</summary>
internal sealed record ProfileCommandContext(
    ProfileCommand Command,
    ActorContext Actor,
    UserProfile? CurrentActor,
    UserProfile? User,
    Guid UserId,
    CommandAuthority Authority,
    DateTimeOffset Now
);
