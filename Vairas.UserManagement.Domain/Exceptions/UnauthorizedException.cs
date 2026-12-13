namespace Vairas.UserManagement.Domain.Exceptions;

/// <summary>The caller could not be identified.</summary>
public abstract class UnauthorizedException(string message, Exception? innerException = null)
    : VairasBaseException(message, innerException);
