namespace Vairas.UserManagement.Domain.Exceptions;

/// <summary>The resource does not exist or is outside the caller's scope.</summary>
public sealed class NotFoundException(
    string code,
    string message = VairasBaseException.DefaultMessage,
    Exception? innerException = null
) : VairasBaseException(code, message, innerException);
