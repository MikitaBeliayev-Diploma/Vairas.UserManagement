using Vairas.UserManagement.Business.Models;
using Vairas.UserManagement.Business.Requests;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Business.Interfaces;

public interface IProfilesService
{
    Task<UserProfileResult> GetMyAsync(ActorContext actor, CancellationToken ct);
    Task<RoleProfileResult> GetMyRoleAsync(ProfileKind kind, ActorContext actor, CancellationToken ct);
    Task<OperationReceipt> ExecuteAsync(ProfileCommand command, ActorContext actor, CancellationToken ct);
    Task<UserProfile?> FindUserAsync(Guid userId, CancellationToken ct);
    Task<RoleProfileResult> FindRoleAsync(ProfileKind kind, Guid profileId, CancellationToken ct);
    Task<UserRoleProfilesResult> FindRoleProfilesAsync(Guid userId, CancellationToken ct);

    /// <summary>Display names of existing users; unknown identifiers are left out.</summary>
    Task<IReadOnlyList<PersonName>> FindNamesAsync(UserNamesRequest request, CancellationToken ct);
}
