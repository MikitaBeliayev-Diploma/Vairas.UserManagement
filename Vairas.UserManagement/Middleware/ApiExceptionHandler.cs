namespace Vairas.UserManagement.Middleware;

public sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext http,
        Exception exception,
        CancellationToken cancellationToken
    )
    {
        // A client that went away is not a server failure; there is nobody to answer.
        if (exception is OperationCanceledException && cancellationToken.IsCancellationRequested)
        {
            return true;
        }

        var (status, code, title) = exception switch
        {
            VairasBaseException e => (e.ToStatusCode(), e.ToErrorCode(), e.Message),
            ValidationException => (
                StatusCodes.Status400BadRequest,
                ApiErrorCodes.ValidationFailed,
                ApiConstants.RequestInvalidTitle
            ),
            _ => (
                StatusCodes.Status500InternalServerError,
                ApiErrorCodes.InternalError,
                ApiConstants.UnexpectedErrorTitle
            ),
        };
        // Exception messages can contain connection strings or SQL parameter values.
        logger.Log(
            status >= 500 ? LogLevel.Error : LogLevel.Warning,
            "Request failed: {Code}, {ExceptionType}, correlation {CorrelationId}",
            code,
            exception.GetType().Name,
            CorrelationMiddleware.GetId(http)
        );
        var errors = exception is ValidationException v
            ? v
                .Errors.GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).Distinct().ToArray())
            : null;
        await http.WriteProblemAsync(status, code, title, errors);
        return true;
    }
}
