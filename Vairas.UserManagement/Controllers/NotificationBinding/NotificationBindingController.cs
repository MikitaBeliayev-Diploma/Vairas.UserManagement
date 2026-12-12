using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vairas.UserManagement.Business.Interfaces;
using Vairas.UserManagement.Controllers.NotificationBinding.Responses;
using Vairas.UserManagement.Domain.Constants;
using Vairas.UserManagement.Domain.Exceptions;
using Vairas.UserManagement.Mappings;
using Vairas.UserManagement.Security.Authorization;

namespace Vairas.UserManagement.Controllers.NotificationBinding;

[Route("internal/v1/users/{userId:guid}/notification-binding"), Authorize(Policy = AuthorizationPolicies.ContactRead)]
public sealed class NotificationBindingController(IUserProfileService profiles) : BaseApiController
{
    /// <summary>Resolve the canonical user's immutable Authentication binding and current activity.</summary>
    [HttpGet(Name = "getNotificationContactBinding")]
    public async Task<ActionResult<NotificationBindingResponse>> Read(Guid userId, CancellationToken ct)
    {
        var user = await profiles.FindUserAsync(userId, ct)
            ?? throw new NotFoundException(ErrorCodes.NotFound, ErrorMessages.NotFound);
        return Ok(user.ToNotificationBindingResponse());
    }
}
