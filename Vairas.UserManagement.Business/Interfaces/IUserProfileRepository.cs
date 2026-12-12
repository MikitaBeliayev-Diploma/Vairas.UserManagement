using Vairas.UserManagement.Business.Dtos;
using Vairas.UserManagement.Business.Models;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Business.Interfaces;

public interface IUserProfileRepository
{
    Task<UserProfile?> FindByIdAsync(Guid userId, CancellationToken ct);
    Task<UserProfile?> FindByIdentityIdAsync(Guid identityId, CancellationToken ct);

    /// <summary>Display names of existing users; unknown identifiers are left out.</summary>
    Task<IReadOnlyList<PersonNameDto>> FindNamesAsync(IReadOnlyCollection<Guid> userIds, CancellationToken ct);
    void Add(UserProfile profile);

    /// <summary>Marks a profile read earlier as changed; saving fails if its revision moved on meanwhile.</summary>
    void Update(UserProfile profile);
}
