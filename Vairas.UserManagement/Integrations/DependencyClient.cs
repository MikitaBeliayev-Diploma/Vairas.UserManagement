namespace Vairas.UserManagement.Integrations;

/// <summary>
/// Base of the typed clients that call another Vairas service: sends JSON with the workload token and turns every
/// transport failure into <see cref="DependencyUnavailableException"/>, so callers never see HTTP details.
/// </summary>
public abstract class DependencyClient(HttpClient http, IWorkloadTokenProvider tokens)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    protected async Task<TResponse> PostAsync<TRequest, TResponse>(
        string baseUrl,
        string path,
        TRequest body,
        CancellationToken ct
    )
    {
        try
        {
            using var message = new HttpRequestMessage(HttpMethod.Post, new Uri(new Uri(baseUrl), path))
            {
                Content = JsonContent.Create(body, options: Json),
            };
            message.Headers.Authorization = new AuthenticationHeaderValue(
                SecurityConstants.BearerScheme,
                await tokens.GetAsync(ct)
            );
            using var response = await http.SendAsync(message, ct);
            if (!response.IsSuccessStatusCode)
            {
                throw new DependencyUnavailableException();
            }

            return await response.Content.ReadFromJsonAsync<TResponse>(Json, ct)
                ?? throw new DependencyUnavailableException();
        }
        catch (Exception ex)
            when (ex is HttpRequestException or JsonException
                || ex is OperationCanceledException && !ct.IsCancellationRequested
            )
        {
            throw new DependencyUnavailableException();
        }
    }
}
