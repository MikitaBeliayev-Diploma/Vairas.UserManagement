namespace Vairas.UserManagement.Integrations;

public sealed record SessionValidationResult(bool Active, Guid IdentityId, Guid SessionId, DateTimeOffset ValidUntil);
