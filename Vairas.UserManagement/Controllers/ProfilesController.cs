using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vairas.UserManagement.Business;
using Vairas.UserManagement.Business.Commands;
using Vairas.UserManagement.Business.Constants;
using Vairas.UserManagement.Business.Interfaces;
using Vairas.UserManagement.Business.Models;
using Vairas.UserManagement.Domain.Entities;
using Vairas.UserManagement.Middleware;
using Vairas.UserManagement.Security;

namespace Vairas.UserManagement.Controllers;

[Route("api/v1/users/me")]
[Authorize(Policy = AuthorizationPolicies.ProfileEntry)]
public sealed class ProfilesController(IUserProfileService profiles, IActorContextFactory actors) : BaseApiController
{
    /// <summary>Read the current user's global profile and role bindings.</summary>
    [HttpGet]
    [ProducesResponseType<UserProfileResult>(200)]
    public async Task<ActionResult<UserProfileResult>> Get(CancellationToken ct) =>
        Ok(await profiles.GetMyAsync(await actors.CreateAsync(HttpContext, ct), ct));

    /// <summary>Create a profile bound to the authenticated identity.</summary>
    [HttpPost]
    [ProducesResponseType<OperationReceipt>(201)]
    public async Task<IActionResult> Create(
        ProfileRequest request,
        [FromHeader(Name = "Idempotency-Key")] Guid operationId,
        CancellationToken ct
    )
    {
        var command = new CreateUserCommand
        {
            OperationId = operationId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            EmailAddress = request.EmailAddress,
            PhoneNumber = request.PhoneNumber,
            ExpectedRevision = request.ExpectedRevision,
        };
        var receipt = await profiles.CreateUserAsync(command, await actors.CreateAsync(HttpContext, ct), ct);
        return CommandResult(this, receipt, true, Request.Path);
    }

    /// <summary>Replace personal information using the expected resource revision.</summary>
    [HttpPut]
    [ProducesResponseType<OperationReceipt>(200)]
    public async Task<IActionResult> Update(
        ProfileRequest request,
        [FromHeader(Name = "Idempotency-Key")] Guid operationId,
        CancellationToken ct
    )
    {
        var command = new UpdateUserCommand
        {
            OperationId = operationId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            EmailAddress = request.EmailAddress,
            PhoneNumber = request.PhoneNumber,
            ExpectedRevision = request.ExpectedRevision,
        };
        var receipt = await profiles.UpdateUserAsync(command, await actors.CreateAsync(HttpContext, ct), ct);
        return CommandResult(this, receipt, false, Request.Path);
    }

    /// <summary>Read a role profile; it does not establish school membership.</summary>
    [HttpGet("{role}-profile")]
    [ProducesResponseType<RoleProfileResult>(200)]
    public async Task<ActionResult<RoleProfileResult>> GetRole(string role, CancellationToken ct) =>
        Ok(await profiles.GetMyRoleAsync(ParseKind(role), await actors.CreateAsync(HttpContext, ct), ct));

    /// <summary>Create or reuse a stable role profile after current authorization checks.</summary>
    [HttpPost("{role}-profile")]
    [ProducesResponseType<OperationReceipt>(201)]
    [ProducesResponseType<OperationReceipt>(200)]
    public async Task<IActionResult> CreateRole(
        string role,
        RoleRequest request,
        [FromHeader(Name = "Idempotency-Key")] Guid operationId,
        CancellationToken ct
    )
    {
        var command = new CreateRoleProfileCommand
        {
            OperationId = operationId,
            Role = ParseKind(role),
            SchoolId = request.SchoolId,
            InvitationId = request.InvitationId,
        };
        var receipt = await profiles.CreateRoleProfileAsync(command, await actors.CreateAsync(HttpContext, ct), ct);
        return CommandResult(this, receipt, true, Request.Path);
    }

    internal static IActionResult CommandResult(
        ControllerBase controller,
        OperationReceipt result,
        bool create,
        string location
    )
    {
        if (result.Outcome == OperationOutcome.Rejected)
        {
            var status = result.Code switch
            {
                OutcomeCodes.NotFound => 404,
                OutcomeCodes.RevisionConflict or OutcomeCodes.ProfileExists => 409,
                _ => 422,
            };
            return controller.Problem(
                statusCode: status,
                title: "The command was rejected.",
                extensions: new Dictionary<string, object?>
                {
                    ["code"] = result.Code,
                    ["correlationId"] = CorrelationMiddleware.GetId(controller.HttpContext),
                    ["operation"] = result,
                }
            );
        }
        return create && result.Code != OutcomeCodes.AlreadyExists
            ? controller.Created(location, result)
            : controller.Ok(result);
    }

    internal static ProfileKind ParseKind(string role) =>
        role.ToLowerInvariant() switch
        {
            "student" => ProfileKind.Student,
            "teacher" => ProfileKind.Teacher,
            "administrator" => ProfileKind.Administrator,
            _ => throw BusinessErrors.Missing(),
        };
}
