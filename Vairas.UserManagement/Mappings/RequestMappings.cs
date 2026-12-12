using Vairas.UserManagement.Business.Commands;
using Vairas.UserManagement.Business.Models;
using Vairas.UserManagement.Controllers.AssistantActor.Requests;
using Vairas.UserManagement.Controllers.InternalProfiles.Requests;
using Vairas.UserManagement.Controllers.Profiles.Requests;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Mappings;

/// <summary>HTTP request to business command. Route values and the idempotency key come from the controller.</summary>
public static class RequestMappings
{
    public static CreateUserCommand ToCreateCommand(this ProfileRequest request, Guid operationId) =>
        new()
        {
            OperationId = operationId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            EmailAddress = request.EmailAddress,
            PhoneNumber = request.PhoneNumber,
            ExpectedRevision = request.ExpectedRevision,
        };

    public static UpdateUserCommand ToUpdateCommand(this ProfileRequest request, Guid operationId) =>
        new()
        {
            OperationId = operationId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            EmailAddress = request.EmailAddress,
            PhoneNumber = request.PhoneNumber,
            ExpectedRevision = request.ExpectedRevision,
        };

    public static CreateRoleProfileCommand ToCommand(this RoleRequest request, Guid operationId, ProfileKind role) =>
        new()
        {
            OperationId = operationId,
            Role = role,
            SchoolId = request.SchoolId,
            InvitationId = request.InvitationId,
        };

    public static DeactivateUserCommand ToCommand(this DeactivateRequest request, Guid operationId, Guid userId) =>
        new()
        {
            OperationId = operationId,
            TargetUserId = userId,
            ExpectedRevision = request.ExpectedRevision,
            Reason = request.Reason,
        };

    public static BootstrapAdministratorCommand ToCommand(
        this BootstrapRequest request,
        Guid operationId,
        Guid userId
    ) =>
        new()
        {
            OperationId = operationId,
            TargetUserId = userId,
            SchoolId = request.SchoolId,
        };

    /// <summary>The assistant acts for a user whose identity and session an owner workload has already verified.</summary>
    public static ActorContext ToActorContext(this AssistantActorRequest request, string correlationId) =>
        new(request.IdentityId, request.SessionId, null, OperationChannel.MCP, correlationId, null);
}
