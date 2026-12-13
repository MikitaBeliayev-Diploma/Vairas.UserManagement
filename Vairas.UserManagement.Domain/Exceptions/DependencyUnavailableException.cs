namespace Vairas.UserManagement.Domain.Exceptions;

/// <summary>Another service did not give a usable answer.</summary>
public sealed class DependencyUnavailableException(
    string message = ErrorMessages.DependencyUnavailable,
    Exception? innerException = null
) : ServiceUnavailableException(message, innerException);
