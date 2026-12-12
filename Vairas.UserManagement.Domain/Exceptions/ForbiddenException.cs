namespace Vairas.UserManagement.Domain.Exceptions;

/// <summary>The caller is authenticated but not allowed to perform the operation.</summary>
public sealed class ForbiddenException(
    string code,
    string message = VairasBaseException.DefaultMessage,
    Exception? innerException = null
) : VairasBaseException(code, message, innerException);
