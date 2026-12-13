namespace Vairas.UserManagement.Domain.Exceptions;

/// <summary>The token does not carry a usable identity and session.</summary>
public sealed class InvalidIdentityException(
    string message = ErrorMessages.InvalidIdentity,
    Exception? innerException = null
) : UnauthorizedException(message, innerException);
