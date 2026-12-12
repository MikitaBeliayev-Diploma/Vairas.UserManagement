using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vairas.UserManagement.Business.Interfaces;
using Vairas.UserManagement.Controllers.AssistantActor.Requests;
using Vairas.UserManagement.Controllers.AssistantActor.Responses;
using Vairas.UserManagement.Domain.Constants;
using Vairas.UserManagement.Domain.Exceptions;
using Vairas.UserManagement.Mappings;
using Vairas.UserManagement.Security.Authorization;

namespace Vairas.UserManagement.Controllers.AssistantActor;

[Route("internal/v1/profiles/assistant-actor"), Authorize(Policy = AuthorizationPolicies.BindingRead)]
public sealed class AssistantActorController(IUserProfileService profiles) : BaseApiController
{
    [HttpPost(Name = "readAssistantActorBinding")]
    public async Task<ActionResult<AssistantActorResponse>> Read(AssistantActorRequest request, CancellationToken ct)
    {
        if (
            User.FindFirst("sub")?.Value
            is not ("school-management" or "scheduling" or "learning-tracking" or "vehicle-management")
        )
        {
            throw new ForbiddenException(ErrorCodes.AccessDenied, ErrorMessages.AccessDenied);
        }

        if (request.IdentityId == Guid.Empty || request.SessionId == Guid.Empty)
        {
            throw new ForbiddenException(ErrorCodes.AccessDenied, ErrorMessages.AccessDenied);
        }

        var actor = request.ToActorContext(HttpContext.TraceIdentifier);
        var profile = await profiles.GetMyAsync(actor, ct);
        return Ok(profile.ToAssistantActorResponse());
    }
}
