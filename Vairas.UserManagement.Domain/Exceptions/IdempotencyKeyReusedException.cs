namespace Vairas.UserManagement.Domain.Exceptions;

/// <summary>The operation ID was already used for a different command.</summary>
public sealed class IdempotencyKeyReusedException(
    string message = ErrorMessages.IdempotencyKeyReused,
    Exception? innerException = null
) : ConflictException(message, innerException);
