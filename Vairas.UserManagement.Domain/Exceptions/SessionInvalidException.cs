namespace Vairas.UserManagement.Domain.Exceptions;

/// <summary>The session behind the token is no longer active.</summary>
public sealed class SessionInvalidException(
    string message = ErrorMessages.SessionInvalid,
    Exception? innerException = null
) : UnauthorizedException(message, innerException);
