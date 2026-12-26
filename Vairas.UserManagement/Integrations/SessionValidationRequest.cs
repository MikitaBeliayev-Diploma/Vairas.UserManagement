namespace Vairas.UserManagement.Integrations;

public sealed record SessionValidationRequest(Guid IdentityId, Guid SessionId);
