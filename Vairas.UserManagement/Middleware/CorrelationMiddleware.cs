namespace Vairas.UserManagement.Middleware;

public sealed class CorrelationMiddleware(RequestDelegate next)
{
    public const string ItemKey = "Vairas.CorrelationId";

    public static string GetId(HttpContext http)
    {
        return http.Items[ItemKey]?.ToString() ?? http.TraceIdentifier;
    }

    public async Task InvokeAsync(HttpContext http)
    {
        var input = http.Request.Headers[ApiConstants.CorrelationIdHeader].ToString();
        var id =
            input.Length is > 0 and <= 128 && input.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.')
                ? input
                : Guid.NewGuid().ToString("N");
        http.Items[ItemKey] = id;
        http.Response.Headers[ApiConstants.CorrelationIdHeader] = id;
        await next(http);
    }
}
