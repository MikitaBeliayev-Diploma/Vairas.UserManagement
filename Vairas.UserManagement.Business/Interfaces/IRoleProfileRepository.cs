using Vairas.UserManagement.Business.Dtos;
using Vairas.UserManagement.Business.Models;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Business.Interfaces;

/// <summary>Student, teacher and administrator profiles of a user, addressed by their kind.</summary>
public interface IRoleProfileRepository
{
    Task<Guid?> FindIdAsync(ProfileKind kind, Guid userId, CancellationToken ct);
    Task<RoleProfileDto?> FindAsync(ProfileKind kind, Guid profileId, CancellationToken ct);
    void Add(ProfileKind kind, Guid profileId, Guid userId, DateTimeOffset createdAt);
}
