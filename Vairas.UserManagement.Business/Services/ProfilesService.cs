using FluentValidation;
using Vairas.UserManagement.Business.Commands;
using Vairas.UserManagement.Business.Interfaces;
using Vairas.UserManagement.Business.Models;
using Vairas.UserManagement.Business.Options;
using Vairas.UserManagement.Business.Requests;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Business.Services;

public sealed partial class ProfilesService(
    IProfileStore store,
    IAuthSessionValidator sessions,
    ISchoolAuthorityClient schools,
    ProfileAccessOptions access,
    TimeProvider clock,
    IValidator<ProfileCommand> validator
) : IProfilesService
{
    public async Task<UserProfileResult> GetMyAsync(ActorContext actor, CancellationToken ct)
    {
        var validUntil = await sessions.ValidateAsync(actor, ct);
        var user = await store.FindIdentityAsync(actor.IdentityId, ct) ?? throw ServiceErrors.Missing();
        EnsureActive(user);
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
            await store.FindRoleIdAsync(ProfileKind.Student, user.UserId, ct),
            await store.FindRoleIdAsync(ProfileKind.Teacher, user.UserId, ct),
            await store.FindRoleIdAsync(ProfileKind.Administrator, user.UserId, ct)
        );
        if (validUntil <= clock.GetUtcNow())
        {
            throw ServiceErrors.Dependency();
        }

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
            _ => throw ServiceErrors.Missing(),
        };
        return id.HasValue ? new(kind, id.Value, user.UserId, true) : throw ServiceErrors.Missing();
    }

    public Task<UserProfile?> FindUserAsync(Guid userId, CancellationToken ct) => store.FindUserAsync(userId, ct);

    public async Task<RoleProfileResult> FindRoleAsync(ProfileKind kind, Guid profileId, CancellationToken ct) =>
        await store.FindRoleAsync(kind, profileId, ct) ?? throw ServiceErrors.Missing();

    public async Task<UserRoleProfilesResult> FindRoleProfilesAsync(Guid userId, CancellationToken ct)
    {
        var user = await store.FindUserAsync(userId, ct) ?? throw ServiceErrors.Missing();
        return new(
            user.UserId,
            user.Status,
            user.Revision,
            await store.FindRoleIdAsync(ProfileKind.Student, userId, ct),
            await store.FindRoleIdAsync(ProfileKind.Teacher, userId, ct),
            await store.FindRoleIdAsync(ProfileKind.Administrator, userId, ct)
        );
    }

    public Task<IReadOnlyList<PersonName>> FindNamesAsync(UserNamesRequest request, CancellationToken ct)
    {
        var ids = request?.UserIds;
        if (
            ids is null
            || ids.Length is 0 or > 500
            || ids.Any(x => x == Guid.Empty)
            || ids.Distinct().Count() != ids.Length
        )
        {
            throw ServiceErrors.Invalid();
        }

        return store.FindNamesAsync(ids, ct);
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
    ) => RunAsync(command.ToProfileCommand(), actor, ApplyRoleProfileAsync, ct);

    public Task<OperationReceipt> BootstrapAdministratorAsync(
        BootstrapAdministratorCommand command,
        ActorContext actor,
        CancellationToken ct
    ) => RunAsync(command.ToProfileCommand(), actor, ApplyRoleProfileAsync, ct);

    private static void EnsureActive(UserProfile user)
    {
        if (user.Status != UserStatus.Active)
        {
            throw ServiceErrors.Forbidden();
        }
    }
}
