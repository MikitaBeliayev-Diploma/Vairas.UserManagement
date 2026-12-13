namespace Vairas.UserManagement.Domain.Exceptions;

/// <summary>Something the service depends on did not answer; the caller may retry.</summary>
public abstract class ServiceUnavailableException(string message, Exception? innerException = null)
    : VairasBaseException(message, innerException);
