namespace Vairas.UserManagement.Configuration;

public static class HttpClientsConfiguration
{
    /// <summary>
    /// Registers the typed clients of the services this one calls. They share one named client, so the timeout and
    /// the correlation header are configured once for every outgoing call, including token acquisition.
    /// </summary>
    public static IServiceCollection AddDependencyHttpClients(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddTransient<DependencyCorrelationHandler>();
        services.AddSingleton<IWorkloadTokenProvider, WorkloadTokenProvider>();
        services
            .AddHttpClient(IntegrationConstants.DependenciesClientName, http =>
                http.Timeout = IntegrationConstants.DependencyTimeout
            )
            .AddHttpMessageHandler<DependencyCorrelationHandler>()
            .AddTypedClient<IAuthSessionValidator, AuthSessionClient>()
            .AddTypedClient<ISchoolAuthorityClient, SchoolAuthorityClient>();
        return services;
    }
}
