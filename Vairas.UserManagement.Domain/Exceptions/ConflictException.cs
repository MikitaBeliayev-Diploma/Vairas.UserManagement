namespace Vairas.UserManagement.Domain.Exceptions;

/// <summary>The resource already exists. More specific conflicts derive from this type.</summary>
public class ConflictException(string message = ErrorMessages.ResourceConflict, Exception? innerException = null)
    : VairasBaseException(message, innerException);
