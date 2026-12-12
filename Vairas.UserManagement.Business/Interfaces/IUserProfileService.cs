using Vairas.UserManagement.Business.Commands;
using Vairas.UserManagement.Business.Dtos;
using Vairas.UserManagement.Business.Models;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Business.Interfaces;

public interface IUserProfileService
{
    Task<UserProfileDto> GetMyAsync(ActorContext actor, CancellationToken ct);
    Task<RoleProfileDto> GetMyRoleAsync(ProfileKind kind, ActorContext actor, CancellationToken ct);
    Task<UserDto?> FindUserAsync(Guid userId, CancellationToken ct);
    Task<RoleProfileDto> FindRoleAsync(ProfileKind kind, Guid profileId, CancellationToken ct);
    Task<UserRoleProfilesDto> FindRoleProfilesAsync(Guid userId, CancellationToken ct);

    /// <summary>
    /// Display names of 1 to 500 distinct users; unknown identifiers are left out.
    /// A missing, empty, oversized or repeating list is refused as invalid.
    /// </summary>
    Task<IReadOnlyList<PersonNameDto>> FindNamesAsync(IReadOnlyCollection<Guid>? userIds, CancellationToken ct);

    Task<OperationReceiptDto> CreateUserAsync(CreateUserCommand command, ActorContext actor, CancellationToken ct);
    Task<OperationReceiptDto> UpdateUserAsync(UpdateUserCommand command, ActorContext actor, CancellationToken ct);
    Task<OperationReceiptDto> DeactivateUserAsync(
        DeactivateUserCommand command,
        ActorContext actor,
        CancellationToken ct
    );
    Task<OperationReceiptDto> CreateRoleProfileAsync(
        CreateRoleProfileCommand command,
        ActorContext actor,
        CancellationToken ct
    );
    Task<OperationReceiptDto> BootstrapAdministratorAsync(
        BootstrapAdministratorCommand command,
        ActorContext actor,
        CancellationToken ct
    );
}
