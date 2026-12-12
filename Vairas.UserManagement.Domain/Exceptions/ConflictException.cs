namespace Vairas.UserManagement.Domain.Exceptions;

/// <summary>The operation conflicts with the current state (stale revision, duplicate or competing change).</summary>
public sealed class ConflictException(
    string code,
    string message = VairasBaseException.DefaultMessage,
    Exception? innerException = null
) : VairasBaseException(code, message, innerException);
