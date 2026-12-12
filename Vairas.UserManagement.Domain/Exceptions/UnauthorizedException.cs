namespace Vairas.UserManagement.Domain.Exceptions;

/// <summary>The caller is not authenticated or the session is invalid.</summary>
public sealed class UnauthorizedException(
    string code,
    string message = VairasBaseException.DefaultMessage,
    Exception? innerException = null
) : VairasBaseException(code, message, innerException);
