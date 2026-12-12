using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Controllers.InternalProfiles.Responses;

/// <summary>Role identifiers bound to one global user, used by consumers reconciling a deactivation; no contact data.</summary>
public sealed record UserRoleProfilesResponse(
    Guid UserId,
    UserStatus Status,
    long Revision,
    Guid? StudentId,
    Guid? TeacherId,
    Guid? AdministratorId
);
