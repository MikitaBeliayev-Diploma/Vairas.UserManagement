using Vairas.UserManagement.Configuration;

namespace Vairas.UserManagement;

public static class DependencyInjection
{
    /// <summary>
    /// Registers everything that belongs to the HTTP host: options, serialization, the OpenAPI document, error
    /// handling, authentication and authorization, outgoing HTTP clients, the message broker, health checks and
    /// telemetry. Each concern keeps its own Configure* class in <c>Configuration/</c>.
    /// </summary>
    public static IServiceCollection AddApi(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddUserManagementOptions(configuration)
            .AddJsonSerialization()
            .AddOpenApiDocument()
            .AddExceptionHandling()
            .AddBearerAuthentication()
            .AddEntryAuthorization()
            .AddDependencyHttpClients()
            .AddMessageBroker()
            .AddServiceHealthChecks()
            .AddServiceTelemetry(configuration);
}
