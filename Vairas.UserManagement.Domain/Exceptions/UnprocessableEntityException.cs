namespace Vairas.UserManagement.Domain.Exceptions;

/// <summary>The request is well formed but violates a business rule.</summary>
public sealed class UnprocessableEntityException(
    string code,
    string message = VairasBaseException.DefaultMessage,
    Exception? innerException = null
) : VairasBaseException(code, message, innerException);
