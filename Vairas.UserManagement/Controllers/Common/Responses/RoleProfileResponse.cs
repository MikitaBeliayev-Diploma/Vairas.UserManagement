using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Controllers.Common.Responses;

/// <summary>Minimal role profile binding; existence does not grant school permissions.</summary>
public sealed record RoleProfileResponse(ProfileKind Kind, Guid ProfileId, Guid UserId, bool Active);
