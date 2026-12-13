namespace Vairas.UserManagement.Configuration;

public static class AuthorizationConfiguration
{
    public static IServiceCollection AddEntryAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(AuthorizationPolicies.ProfileEntry, policy =>
                policy.AddRequirements(new ProfileEntryRequirement())
            );
            foreach (var scope in AuthorizationPolicies.WorkloadScopes)
            {
                options.AddPolicy(scope, policy => policy.AddRequirements(new ProfileEntryRequirement(scope)));
            }
        });
        services.AddScoped<IAuthorizationHandler, ProfileEntryAuthorizationHandler>();
        services.AddScoped<IActorContextFactory, ActorContextFactory>();
        return services;
    }
}
