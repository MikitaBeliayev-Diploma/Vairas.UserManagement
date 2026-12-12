using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Vairas.UserManagement.Business.Models;
using Vairas.UserManagement.Domain.Constants;
using Vairas.UserManagement.Domain.Entities;
using Vairas.UserManagement.Domain.Exceptions;
using Vairas.UserManagement.Middleware;

namespace Vairas.UserManagement.Security.Actors;

public sealed class ActorContextFactory : IActorContextFactory
{
    public async Task<ActorContext> CreateAsync(HttpContext http, CancellationToken ct)
    {
        var user = await http.AuthenticateAsync("User");
        if (
            !user.Succeeded
            || user.Principal is null
            || !Guid.TryParse(user.Principal.FindFirstValue("sub"), out var identityId)
            || identityId == Guid.Empty
            || !Guid.TryParse(user.Principal.FindFirstValue("sid"), out var sessionId)
            || sessionId == Guid.Empty
        )
        {
            throw new UnauthorizedException(ErrorCodes.InvalidIdentity, ErrorMessages.InvalidIdentity);
        }

        var channel = OperationChannel.Web;
        string? workload = null;
        if (http.Request.Path.StartsWithSegments("/internal"))
        {
            var service = await http.AuthenticateAsync("Workload");
            if (!service.Succeeded)
            {
                throw new ForbiddenException(ErrorCodes.AccessDenied, ErrorMessages.AccessDenied);
            }

            workload = service.Principal!.FindFirstValue("sub")
                ?? throw new ForbiddenException(ErrorCodes.AccessDenied, ErrorMessages.AccessDenied);
            channel = OperationChannel.Internal;
        }
        return new(identityId, sessionId, workload, channel, CorrelationMiddleware.GetId(http), Activity.Current?.Id);
    }
}
