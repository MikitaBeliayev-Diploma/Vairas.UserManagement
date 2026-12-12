namespace Vairas.UserManagement.Domain.Exceptions;

/// <summary>The request is malformed or fails validation.</summary>
public sealed class BadRequestException(
    string code,
    string message = VairasBaseException.DefaultMessage,
    Exception? innerException = null
) : VairasBaseException(code, message, innerException);
