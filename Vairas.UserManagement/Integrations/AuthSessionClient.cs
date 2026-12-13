namespace Vairas.UserManagement.Integrations;

public sealed class AuthSessionClient(
    HttpClient http,
    IWorkloadTokenProvider tokens,
    IOptions<DependencyOptions> options,
    TimeProvider clock
) : DependencyClient(http, tokens), IAuthSessionValidator
{
    public async Task<DateTimeOffset> ValidateAsync(ActorContext actor, CancellationToken ct)
    {
        var result = await PostAsync<SessionValidationRequest, SessionValidationResult>(
            options.Value.AuthBaseUrl,
            IntegrationConstants.SessionValidationPath,
            new(actor.IdentityId, actor.SessionId),
            ct
        );
        if (result.ValidUntil <= clock.GetUtcNow())
        {
            throw new ServiceUnavailableException();
        }

        if (!result.Active || result.IdentityId != actor.IdentityId || result.SessionId != actor.SessionId)
        {
            throw new UnauthorizedException(ErrorMessages.SessionInvalid);
        }
        // A lock wait may not extend an old admission decision indefinitely.
        return result.ValidUntil < clock.GetUtcNow().AddSeconds(30)
            ? result.ValidUntil
            : clock.GetUtcNow().AddSeconds(30);
    }
}
