using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Business.Interfaces;

/// <summary>The journal of executed commands; it also answers idempotent replays.</summary>
public interface IProfileOperationRepository
{
    Task<ProfileOperation?> FindByIdAsync(Guid operationId, CancellationToken ct);
    void Add(ProfileOperation operation);
}
