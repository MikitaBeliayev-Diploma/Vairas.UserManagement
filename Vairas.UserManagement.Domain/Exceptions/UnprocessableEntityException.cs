namespace Vairas.UserManagement.Domain.Exceptions;

/// <summary>The command is understood but cannot be applied.</summary>
public abstract class UnprocessableEntityException(string message, Exception? innerException = null)
    : VairasBaseException(message, innerException);
