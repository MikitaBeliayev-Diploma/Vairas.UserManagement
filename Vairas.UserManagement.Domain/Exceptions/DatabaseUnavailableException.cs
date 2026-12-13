namespace Vairas.UserManagement.Domain.Exceptions;

/// <summary>The database could not complete the transaction.</summary>
public sealed class DatabaseUnavailableException(
    string message = ErrorMessages.DatabaseUnavailable,
    Exception? innerException = null
) : ServiceUnavailableException(message, innerException);
