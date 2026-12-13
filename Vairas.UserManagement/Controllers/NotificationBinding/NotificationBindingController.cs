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
