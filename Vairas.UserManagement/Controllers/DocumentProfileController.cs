using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vairas.UserManagement.Business;
using Vairas.UserManagement.Business.Interfaces;
using Vairas.UserManagement.Mappings;
using Vairas.UserManagement.Responses;
using Vairas.UserManagement.Security;

namespace Vairas.UserManagement.Controllers;

[Route("internal/v1/users/{userId:guid}/document-profile"), Authorize(Policy = AuthorizationPolicies.DocumentsRead)]
public sealed class DocumentProfileController(IUserProfileService profiles) : BaseApiController
{
    /// <summary>Read current name and profile revision without contacts or credentials.</summary>
    [HttpGet(Name = "getDocumentProfile")]
    public async Task<ActionResult<DocumentProfileResponse>> Read(Guid userId, CancellationToken ct)
    {
        var user = await profiles.FindUserAsync(userId, ct) ?? throw BusinessErrors.Missing();
        return Ok(user.ToDocumentProfileResponse());
    }
}
