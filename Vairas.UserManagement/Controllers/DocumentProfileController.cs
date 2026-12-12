using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vairas.UserManagement.Business.Interfaces;
using Vairas.UserManagement.Domain.Constants;
using Vairas.UserManagement.Domain.Exceptions;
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
        var user = await profiles.FindUserAsync(userId, ct)
            ?? throw new NotFoundException(ErrorCodes.NotFound, ErrorMessages.NotFound);
        return Ok(user.ToDocumentProfileResponse());
    }
}
