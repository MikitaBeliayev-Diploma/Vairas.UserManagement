using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Business.Dtos;

/// <summary>Minimal role profile binding; existence does not grant school permissions.</summary>
public sealed record RoleProfileDto(ProfileKind Kind, Guid ProfileId, Guid UserId, bool Active);
