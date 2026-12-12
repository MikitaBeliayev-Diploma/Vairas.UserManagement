using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Vairas.UserManagement.Configuration.Options;

namespace Vairas.UserManagement.Security.Authorization;

public sealed class ProfileEntryAuthorizationHandler(IOptions<JwtOptions> settings)
    : AuthorizationHandler<ProfileEntryRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ProfileEntryRequirement requirement
    )
    {
        if (context.Resource is not HttpContext http)
        {
            return;
        }

        if (!http.Request.Path.StartsWithSegments("/internal"))
        {
            if ((await http.AuthenticateAsync("User")).Succeeded)
            {
                context.Succeed(requirement);
            }

            return;
        }
        var result = await http.AuthenticateAsync("Workload");
        if (!result.Succeeded || result.Principal is null)
        {
            return;
        }

        var client = result.Principal.FindFirstValue("sub");
        // An internal route must name its scope; a policy without one grants nothing to a workload.
        if (requirement.Scope is not { } required)
        {
            return;
        }

        var scopes = result
            .Principal.FindAll("scope")
            .SelectMany(x => x.Value.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        if (
            client is not null
            && settings.Value.WorkloadClients.TryGetValue(client, out var allowed)
            && allowed.Contains(required, StringComparer.Ordinal)
            && scopes.Contains(required, StringComparer.Ordinal)
        )
        {
            context.Succeed(requirement);
        }
    }
}
