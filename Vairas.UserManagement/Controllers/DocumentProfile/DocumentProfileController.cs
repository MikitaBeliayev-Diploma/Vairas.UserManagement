namespace Vairas.UserManagement.Controllers.DocumentProfile;

[Route("internal/v1/users/{userId:guid}/document-profile"), Authorize(Policy = AuthorizationPolicies.DocumentsRead)]
public sealed class DocumentProfileController(IUserProfileService profiles) : BaseApiController
{
    /// <summary>Read current name and profile revision without contacts or credentials.</summary>
    [HttpGet(Name = "getDocumentProfile")]
    public async Task<ActionResult<DocumentProfileResponse>> Read(Guid userId, CancellationToken ct)
    {
        var user = await profiles.FindUserAsync(userId, ct)
            ?? throw new NotFoundException(ErrorCodes.NotFound, ErrorMessages.NotFound);
        return Ok(user.ToDocumentProfileResponse());
    }
}
