namespace Vairas.UserManagement.Domain.Constants;

/// <summary>Messages of the expected errors. They are shown to clients and must not carry internal details.</summary>
public static class ErrorMessages
{
    public const string AccessDenied = "Access denied.";
    public const string AssistantWriteNotSupported = "Profile changes are not available through the assistant.";
    public const string AuthenticationRequired = "Authentication required.";
    public const string BusinessRuleRejected = "The command violates a business rule.";
    public const string DatabaseUnavailable = "The database is unavailable.";
    public const string DependencyUnavailable = "A required dependency is unavailable.";
    public const string IdempotencyKeyReused = "The operation ID is already in use.";
    public const string InvalidIdentity = "A valid user token with a session is required.";
    public const string NotFound = "Resource not found or not visible.";
    public const string RequestNotValid = "The request is not valid.";
    public const string ResourceConflict = "The resource already exists.";
    public const string RevisionConflict = "The resource has changed.";
    public const string SessionInvalid = "The session is not active.";
}
