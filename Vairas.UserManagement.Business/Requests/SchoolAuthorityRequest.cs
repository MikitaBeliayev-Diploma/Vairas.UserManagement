using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Business.Requests;

public sealed record SchoolAuthorityRequest(
    Guid ActorUserId,
    Guid TargetUserId,
    Guid SchoolId,
    Guid? InvitationId,
    ProfileKind Role,
    bool Bootstrap
);
