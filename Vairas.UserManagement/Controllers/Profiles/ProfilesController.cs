using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vairas.UserManagement.Business.Interfaces;
using Vairas.UserManagement.Controllers.Common.Responses;
using Vairas.UserManagement.Controllers.Profiles.Requests;
using Vairas.UserManagement.Controllers.Profiles.Responses;
using Vairas.UserManagement.Mappings;
using Vairas.UserManagement.Security.Actors;
using Vairas.UserManagement.Security.Authorization;

namespace Vairas.UserManagement.Controllers.Profiles;

[Route("api/v1/users/me")]
[Authorize(Policy = AuthorizationPolicies.ProfileEntry)]
public sealed class ProfilesController(IUserProfileService profiles, IActorContextFactory actors) : BaseApiController
{
    /// <summary>Read the current user's global profile and role bindings.</summary>
    [HttpGet]
    [ProducesResponseType<UserProfileResponse>(200)]
    public async Task<ActionResult<UserProfileResponse>> Get(CancellationToken ct)
    {
        var profile = await profiles.GetMyAsync(await actors.CreateAsync(HttpContext, ct), ct);
        return Ok(profile.ToResponse());
    }

    /// <summary>Create a profile bound to the authenticated identity.</summary>
    [HttpPost]
    [ProducesResponseType<OperationReceiptResponse>(201)]
    public async Task<IActionResult> Create(
        ProfileRequest request,
        [FromHeader(Name = "Idempotency-Key")] Guid operationId,
        CancellationToken ct
    )
    {
        var command = request.ToCreateCommand(operationId);
        var receipt = await profiles.CreateUserAsync(command, await actors.CreateAsync(HttpContext, ct), ct);
        return CommandResult(receipt, true, Request.Path);
    }

    /// <summary>Replace personal information using the expected resource revision.</summary>
    [HttpPut]
    [ProducesResponseType<OperationReceiptResponse>(200)]
    public async Task<IActionResult> Update(
        ProfileRequest request,
        [FromHeader(Name = "Idempotency-Key")] Guid operationId,
        CancellationToken ct
    )
    {
        var command = request.ToUpdateCommand(operationId);
        var receipt = await profiles.UpdateUserAsync(command, await actors.CreateAsync(HttpContext, ct), ct);
        return CommandResult(receipt, false, Request.Path);
    }

    /// <summary>Read a role profile; it does not establish school membership.</summary>
    [HttpGet("{role}-profile")]
    [ProducesResponseType<RoleProfileResponse>(200)]
    public async Task<ActionResult<RoleProfileResponse>> GetRole(string role, CancellationToken ct)
    {
        var kind = ParseProfileKind(role);
        var profile = await profiles.GetMyRoleAsync(kind, await actors.CreateAsync(HttpContext, ct), ct);
        return Ok(profile.ToResponse());
    }

    /// <summary>Create or reuse a stable role profile after current authorization checks.</summary>
    [HttpPost("{role}-profile")]
    [ProducesResponseType<OperationReceiptResponse>(201)]
    [ProducesResponseType<OperationReceiptResponse>(200)]
    public async Task<IActionResult> CreateRole(
        string role,
        RoleRequest request,
        [FromHeader(Name = "Idempotency-Key")] Guid operationId,
        CancellationToken ct
    )
    {
        var command = request.ToCommand(operationId, ParseProfileKind(role));
        var receipt = await profiles.CreateRoleProfileAsync(command, await actors.CreateAsync(HttpContext, ct), ct);
        return CommandResult(receipt, true, Request.Path);
    }
}
