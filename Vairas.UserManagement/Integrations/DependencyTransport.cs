using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using Vairas.UserManagement.Domain.Constants;
using Vairas.UserManagement.Domain.Exceptions;

namespace Vairas.UserManagement.Integrations;

public sealed class DependencyTransport(IHttpClientFactory factory, IWorkloadTokenProvider tokens)
{
    public async Task<TResponse> PostAsync<TRequest, TResponse>(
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
                Content = JsonContent.Create(
                    body,
                    options: new JsonSerializerOptions(JsonSerializerDefaults.Web)
                    {
                        Converters = { new JsonStringEnumConverter() },
                    }
                ),
            };
            message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", await tokens.GetAsync(ct));
            using var response = await factory.CreateClient("dependencies").SendAsync(message, ct);
            if (!response.IsSuccessStatusCode)
            {
                throw new ServiceUnavailableException(
                    ErrorCodes.DependencyUnavailable,
                    ErrorMessages.DependencyUnavailable
                );
            }

            return await response.Content.ReadFromJsonAsync<TResponse>(
                new JsonSerializerOptions(JsonSerializerDefaults.Web)
                {
                    Converters = { new JsonStringEnumConverter() },
                },
                ct
            )
                ?? throw new ServiceUnavailableException(
                    ErrorCodes.DependencyUnavailable,
                    ErrorMessages.DependencyUnavailable
                );
        }
        catch (Exception ex)
            when (ex is HttpRequestException or JsonException
                || ex is OperationCanceledException && !ct.IsCancellationRequested
            )
        {
            throw new ServiceUnavailableException(
                ErrorCodes.DependencyUnavailable,
                ErrorMessages.DependencyUnavailable
            );
        }
    }
}
