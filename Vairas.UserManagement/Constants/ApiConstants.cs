namespace Vairas.UserManagement.Constants;

/// <summary>Names that are part of the HTTP contract: headers, problem fields and the texts of problem responses.</summary>
public static class ApiConstants
{
    public const string IdempotencyKeyHeader = "Idempotency-Key";
    public const string CorrelationIdHeader = "X-Correlation-ID";
    public const string UserAuthorizationHeader = "X-User-Authorization";

    /// <summary>Routes under this prefix are called by other services, never by a browser.</summary>
    public const string InternalRoutePrefix = "/internal";

    public const string ProblemContentType = "application/problem+json";
    public const string ProblemTypeFormat = "https://httpstatuses.com/{0}";
    public const string ProblemCodeField = "code";
    public const string ProblemCorrelationIdField = "correlationId";
    public const string ProblemOperationField = "operation";

    public const string RequestInvalidTitle = "The request is invalid.";
    public const string RequestNotProcessedTitle = "The request could not be processed.";
    public const string CommandRejectedTitle = "The command was rejected.";
    public const string UnexpectedErrorTitle = "An unexpected error occurred.";
    public const string AuthenticationRequiredTitle = "Authentication required.";
    public const string AccessDeniedTitle = "Access denied.";
}
