namespace Vairas.UserManagement.Utils;

/// <summary>What an expected error means over HTTP. The exception type is the only input.</summary>
public static class ExceptionExtensions
{
    public static int ToStatusCode(this VairasBaseException exception) =>
        exception switch
        {
            BadRequestException => StatusCodes.Status400BadRequest,
            UnauthorizedException => StatusCodes.Status401Unauthorized,
            ForbiddenException => StatusCodes.Status403Forbidden,
            NotFoundException => StatusCodes.Status404NotFound,
            ConflictException => StatusCodes.Status409Conflict,
            UnprocessableEntityException => StatusCodes.Status422UnprocessableEntity,
            ServiceUnavailableException => StatusCodes.Status503ServiceUnavailable,
            _ => StatusCodes.Status500InternalServerError,
        };

    public static string ToErrorCode(this VairasBaseException exception) =>
        exception switch
        {
            BadRequestException => ApiErrorCodes.ValidationFailed,
            InvalidIdentityException => ApiErrorCodes.InvalidIdentity,
            SessionInvalidException => ApiErrorCodes.SessionInvalid,
            ForbiddenException => ApiErrorCodes.AccessDenied,
            NotFoundException => ApiErrorCodes.NotFound,
            // The specific conflicts come first: they derive from ConflictException.
            RevisionConflictException => ApiErrorCodes.RevisionConflict,
            IdempotencyKeyReusedException => ApiErrorCodes.IdempotencyKeyReused,
            BusinessRuleRejectedException => ApiErrorCodes.BusinessRuleRejected,
            ConflictException => ApiErrorCodes.ResourceConflict,
            AssistantWriteNotSupportedException => ApiErrorCodes.AssistantWriteNotSupported,
            DependencyUnavailableException => ApiErrorCodes.DependencyUnavailable,
            DatabaseUnavailableException => ApiErrorCodes.DatabaseUnavailable,
            _ => ApiErrorCodes.InternalError,
        };
}
