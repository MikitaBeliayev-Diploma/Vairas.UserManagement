using Microsoft.Extensions.Options;
using Vairas.UserManagement.Business.Interfaces;
using Vairas.UserManagement.Business.Models;
using Vairas.UserManagement.Configuration.Options;
using Vairas.UserManagement.Domain.Constants;
using Vairas.UserManagement.Domain.Exceptions;

namespace Vairas.UserManagement.Integrations;

public sealed class AuthSessionClient(
    DependencyTransport transport,
    IOptions<DependencyOptions> options,
    TimeProvider clock
) : IAuthSessionValidator
{
    public async Task<DateTimeOffset> ValidateAsync(ActorContext actor, CancellationToken ct)
    {
        var result = await transport.PostAsync<SessionValidationRequest, SessionValidationResult>(
            options.Value.AuthBaseUrl,
            "internal/v1/sessions/validate",
            new(actor.IdentityId, actor.SessionId),
            ct
        );
        if (result.ValidUntil <= clock.GetUtcNow())
        {
            throw new ServiceUnavailableException(
                ErrorCodes.DependencyUnavailable,
                ErrorMessages.DependencyUnavailable
            );
        }

        if (!result.Active || result.IdentityId != actor.IdentityId || result.SessionId != actor.SessionId)
        {
            throw new UnauthorizedException(ErrorCodes.SessionInvalid, ErrorMessages.SessionInvalid);
        }
        // A lock wait may not extend an old admission decision indefinitely.
        return result.ValidUntil < clock.GetUtcNow().AddSeconds(30)
            ? result.ValidUntil
            : clock.GetUtcNow().AddSeconds(30);
    }
}
