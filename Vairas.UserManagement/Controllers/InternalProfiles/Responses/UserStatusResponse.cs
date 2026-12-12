namespace Vairas.UserManagement.Controllers.InternalProfiles.Responses;

/// <summary>Authoritative global operational status.</summary>
public sealed record UserStatusResponse(Guid UserId, bool Active);
