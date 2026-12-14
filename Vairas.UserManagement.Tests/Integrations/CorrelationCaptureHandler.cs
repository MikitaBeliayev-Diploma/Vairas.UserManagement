namespace Vairas.UserManagement.Tests.Integrations;

/// <summary>Remembers the correlation ID each outgoing request carried, by request path.</summary>
internal sealed class CorrelationCaptureHandler : HttpMessageHandler
{
    public ConcurrentDictionary<string, string> Captured { get; } = new();

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        Captured[request.RequestUri!.AbsolutePath] = request.Headers.TryGetValues("X-Correlation-ID", out var values)
            ? values.Single()
            : "";
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
    }
}
