namespace Vairas.UserManagement.Controllers.AssistantActor;

[Route("internal/v1/profiles/assistant-actor"), Authorize(Policy = AuthorizationPolicies.BindingRead)]
public sealed class AssistantActorController(IUserProfileService profiles) : VairasApiBaseController
{
    [HttpPost(Name = "readAssistantActorBinding")]
    public async Task<ActionResult<AssistantActorResponse>> Read(AssistantActorRequest request, CancellationToken ct)
    {
        var client = ReadClaimValue(SecurityConstants.SubjectClaim);
        if (client is null || !SecurityConstants.AssistantActorClients.Contains(client))
        {
            throw new ForbiddenException();
        }

        if (request.IdentityId == Guid.Empty || request.SessionId == Guid.Empty)
        {
            throw new ForbiddenException();
        }

        var actor = request.ToActorContext(HttpContext.TraceIdentifier);
        var profile = await profiles.GetMyAsync(actor, ct);
        return Ok(profile.ToAssistantActorResponse());
    }
}
