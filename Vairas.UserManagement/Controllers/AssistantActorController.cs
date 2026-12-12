using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vairas.UserManagement.Business;
using Vairas.UserManagement.Business.Interfaces;
using Vairas.UserManagement.Mappings;
using Vairas.UserManagement.Requests;
using Vairas.UserManagement.Responses;
using Vairas.UserManagement.Security;

namespace Vairas.UserManagement.Controllers;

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
            throw BusinessErrors.Forbidden();
        }

        if (request.IdentityId == Guid.Empty || request.SessionId == Guid.Empty)
        {
            throw BusinessErrors.Forbidden();
        }

        var actor = request.ToActorContext(HttpContext.TraceIdentifier);
        var profile = await profiles.GetMyAsync(actor, ct);
        return Ok(profile.ToAssistantActorResponse());
    }
}
