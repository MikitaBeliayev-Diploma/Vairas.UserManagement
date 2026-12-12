namespace Vairas.UserManagement.Domain.Exceptions;

/// <summary>A dependency or the database is temporarily unavailable.</summary>
public sealed class ServiceUnavailableException(
    string code,
    string message = VairasBaseException.DefaultMessage,
    Exception? innerException = null
) : VairasBaseException(code, message, innerException);
