using Vairas.UserManagement.Business.Commands;
using Vairas.UserManagement.Business.Models;
using Vairas.UserManagement.Business.Requests;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Business.Interfaces;

public interface IUserProfileService
{
    Task<UserProfileResult> GetMyAsync(ActorContext actor, CancellationToken ct);
    Task<RoleProfileResult> GetMyRoleAsync(ProfileKind kind, ActorContext actor, CancellationToken ct);
    Task<UserProfile?> FindUserAsync(Guid userId, CancellationToken ct);
    Task<RoleProfileResult> FindRoleAsync(ProfileKind kind, Guid profileId, CancellationToken ct);
    Task<UserRoleProfilesResult> FindRoleProfilesAsync(Guid userId, CancellationToken ct);

    /// <summary>Display names of existing users; unknown identifiers are left out.</summary>
    Task<IReadOnlyList<PersonName>> FindNamesAsync(UserNamesRequest request, CancellationToken ct);

    Task<OperationReceipt> CreateUserAsync(CreateUserCommand command, ActorContext actor, CancellationToken ct);
    Task<OperationReceipt> UpdateUserAsync(UpdateUserCommand command, ActorContext actor, CancellationToken ct);
    Task<OperationReceipt> DeactivateUserAsync(DeactivateUserCommand command, ActorContext actor, CancellationToken ct);
    Task<OperationReceipt> CreateRoleProfileAsync(
        CreateRoleProfileCommand command,
        ActorContext actor,
        CancellationToken ct
    );
    Task<OperationReceipt> BootstrapAdministratorAsync(
        BootstrapAdministratorCommand command,
        ActorContext actor,
        CancellationToken ct
    );
}
