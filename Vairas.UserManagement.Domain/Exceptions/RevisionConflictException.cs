namespace Vairas.UserManagement.Domain.Exceptions;

/// <summary>The resource was changed by somebody else since the caller read it.</summary>
public sealed class RevisionConflictException(
    string message = ErrorMessages.RevisionConflict,
    Exception? innerException = null
) : ConflictException(message, innerException);
