namespace Vairas.UserManagement.Domain.Exceptions;

/// <summary>The stored data would break a business rule enforced by the database.</summary>
public sealed class BusinessRuleRejectedException(
    string message = ErrorMessages.BusinessRuleRejected,
    Exception? innerException = null
) : ConflictException(message, innerException);
