using Microsoft.AspNetCore.Authorization;
using Vairas.UserManagement.Security;

namespace Vairas.UserManagement.Configuration;

public static class ConfigureAuthorization
{
    public static IServiceCollection AddEntryAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(AuthorizationPolicies.ProfileEntry, policy =>
                policy.AddRequirements(new EntryRequirement())
            );
            foreach (var scope in AuthorizationPolicies.WorkloadScopes)
            {
                options.AddPolicy(scope, policy => policy.AddRequirements(new EntryRequirement(scope)));
            }
        });
        services.AddScoped<IAuthorizationHandler, EntryHandler>();
        services.AddScoped<IActorContextFactory, ActorContextFactory>();
        return services;
    }
}
