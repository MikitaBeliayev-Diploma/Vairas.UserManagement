namespace Vairas.UserManagement.Security.Actors;

public sealed class ActorContextFactory : IActorContextFactory
{
    public async Task<ActorContext> CreateAsync(HttpContext http, CancellationToken ct)
    {
        var user = await http.AuthenticateAsync(SecurityConstants.UserScheme);
        if (
            !user.Succeeded
            || user.Principal is null
            || !Guid.TryParse(user.Principal.FindFirstValue(SecurityConstants.SubjectClaim), out var identityId)
            || identityId == Guid.Empty
            || !Guid.TryParse(user.Principal.FindFirstValue(SecurityConstants.SessionIdClaim), out var sessionId)
            || sessionId == Guid.Empty
        )
        {
            throw new UnauthorizedException(ErrorMessages.InvalidIdentity);
        }

        var channel = OperationChannel.Web;
        string? workload = null;
        if (http.Request.Path.StartsWithSegments(ApiConstants.InternalRoutePrefix))
        {
            var service = await http.AuthenticateAsync(SecurityConstants.WorkloadScheme);
            if (!service.Succeeded)
            {
                throw new ForbiddenException();
            }

            workload = service.Principal!.FindFirstValue(SecurityConstants.SubjectClaim)
                ?? throw new ForbiddenException();
            channel = OperationChannel.Internal;
        }
        return new(identityId, sessionId, workload, channel, CorrelationMiddleware.GetId(http), Activity.Current?.Id);
    }
}
