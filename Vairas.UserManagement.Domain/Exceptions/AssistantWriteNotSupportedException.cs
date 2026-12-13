namespace Vairas.UserManagement.Domain.Exceptions;

/// <summary>Profiles cannot be changed through the assistant channel.</summary>
public sealed class AssistantWriteNotSupportedException(
    string message = ErrorMessages.AssistantWriteNotSupported,
    Exception? innerException = null
) : UnprocessableEntityException(message, innerException);
