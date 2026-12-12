using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vairas.UserManagement.Business.Interfaces;
using Vairas.UserManagement.Controllers.Common.Responses;
using Vairas.UserManagement.Controllers.InternalProfiles.Requests;
using Vairas.UserManagement.Controllers.InternalProfiles.Responses;
using Vairas.UserManagement.Domain.Constants;
using Vairas.UserManagement.Domain.Exceptions;
using Vairas.UserManagement.Mappings;
using Vairas.UserManagement.Security.Actors;
using Vairas.UserManagement.Security.Authorization;

namespace Vairas.UserManagement.Controllers.InternalProfiles;

[Route("internal/v1")]
public sealed class InternalProfilesController(IUserProfileService profiles, IActorContextFactory actors)
    : BaseApiController
{
    /// <summary>Read operational status using a permitted workload identity.</summary>
    [HttpGet("users/{userId:guid}/status")]
    [Authorize(Policy = AuthorizationPolicies.StatusRead)]
    public async Task<ActionResult<UserStatusResponse>> Status(Guid userId, CancellationToken ct)
    {
        var user = await profiles.FindUserAsync(userId, ct)
            ?? throw new NotFoundException(ErrorCodes.NotFound, ErrorMessages.NotFound);
        return Ok(user.ToStatusResponse());
    }

    /// <summary>Read a minimal contact projection for a configured notification/document workload.</summary>
    [HttpGet("users/{userId:guid}/contact")]
    [Authorize(Policy = AuthorizationPolicies.ContactRead)]
    public async Task<ActionResult<UserContactResponse>> Contact(Guid userId, CancellationToken ct)
    {
        var user = await profiles.FindUserAsync(userId, ct)
            ?? throw new NotFoundException(ErrorCodes.NotFound, ErrorMessages.NotFound);
        return Ok(user.ToContactResponse());
    }

    /// <summary>Read display names and role identifiers of up to 500 users for a configured School workload. No contacts or credentials; unknown users are left out.</summary>
    [HttpPost("users/names", Name = "listUserNames")]
    [Authorize(Policy = AuthorizationPolicies.NamesRead)]
    public async Task<ActionResult<IReadOnlyList<PersonNameResponse>>> Names(
        UserNamesRequest request,
        CancellationToken ct
    )
    {
        var names = await profiles.FindNamesAsync(request?.UserIds, ct);
        return Ok(names.Select(name => name.ToResponse()).ToList());
    }

    /// <summary>Resolve a global user to its role identifiers and current status, for deactivation reconciliation.</summary>
    [HttpGet("users/{userId:guid}/role-profiles")]
    [Authorize(Policy = AuthorizationPolicies.BindingRead)]
    public async Task<ActionResult<UserRoleProfilesResponse>> RoleProfiles(Guid userId, CancellationToken ct)
    {
        var roleProfiles = await profiles.FindRoleProfilesAsync(userId, ct);
        return Ok(roleProfiles.ToResponse());
    }

    /// <summary>Resolve a role identifier to its global user and active state.</summary>
    [HttpGet("profiles/{kind}/{profileId:guid}")]
    [Authorize(Policy = AuthorizationPolicies.BindingRead)]
    public async Task<ActionResult<RoleProfileResponse>> Binding(string kind, Guid profileId, CancellationToken ct)
    {
        var role = await profiles.FindRoleAsync(ParseProfileKind(kind), profileId, ct);
        return Ok(role.ToResponse());
    }

    /// <summary>Deactivate a global user using both platform-operator and workload authorization.</summary>
    [HttpPost("users/{userId:guid}/deactivate")]
    [Authorize(Policy = AuthorizationPolicies.Deactivate)]
    public async Task<IActionResult> Deactivate(
        Guid userId,
        DeactivateRequest request,
        [FromHeader(Name = "Idempotency-Key")] Guid operationId,
        CancellationToken ct
    )
    {
        var command = request.ToCommand(operationId, userId);
        var receipt = await profiles.DeactivateUserAsync(command, await actors.CreateAsync(HttpContext, ct), ct);
        return CommandResult(receipt, false, "");
    }

    /// <summary>Bootstrap an administrator after checking platform and school authority.</summary>
    [HttpPost("users/{userId:guid}/administrator-profile/bootstrap")]
    [Authorize(Policy = AuthorizationPolicies.Bootstrap)]
    public async Task<IActionResult> Bootstrap(
        Guid userId,
        BootstrapRequest request,
        [FromHeader(Name = "Idempotency-Key")] Guid operationId,
        CancellationToken ct
    )
    {
        var command = request.ToCommand(operationId, userId);
        var receipt = await profiles.BootstrapAdministratorAsync(
            command,
            await actors.CreateAsync(HttpContext, ct),
            ct
        );
        return CommandResult(receipt, true, $"/internal/v1/profiles/administrator/{receipt.TargetId:D}");
    }
}
