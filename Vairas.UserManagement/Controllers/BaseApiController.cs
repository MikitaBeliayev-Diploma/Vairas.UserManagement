using Microsoft.AspNetCore.Mvc;
using Vairas.UserManagement.Business.Constants;
using Vairas.UserManagement.Business.Dtos;
using Vairas.UserManagement.Domain.Constants;
using Vairas.UserManagement.Domain.Entities;
using Vairas.UserManagement.Domain.Exceptions;
using Vairas.UserManagement.Mappings;
using Vairas.UserManagement.Middleware;

namespace Vairas.UserManagement.Controllers;

/// <summary>
/// Common HTTP-level contract for MVC controllers: automatic model validation (converted to the VALIDATION_FAILED
/// problem by ConfigureExceptionHandling) and binding-source inference. Authorization stays on each controller.
/// </summary>
[ApiController]
public abstract class BaseApiController : ControllerBase
{
    /// <summary>
    /// Turns a command receipt into the HTTP answer: a rejection is a problem, a first creation is 201 and
    /// everything else, including a repeated creation, is 200.
    /// </summary>
    protected IActionResult CommandResult(OperationReceiptDto receipt, bool create, string location)
    {
        var response = receipt.ToResponse();
        if (receipt.Outcome == OperationOutcome.Rejected)
        {
            var status = receipt.Code switch
            {
                OutcomeCodes.NotFound => StatusCodes.Status404NotFound,
                OutcomeCodes.RevisionConflict or OutcomeCodes.ProfileExists => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status422UnprocessableEntity,
            };
            return Problem(
                statusCode: status,
                title: "The command was rejected.",
                extensions: new Dictionary<string, object?>
                {
                    ["code"] = receipt.Code,
                    ["correlationId"] = CorrelationMiddleware.GetId(HttpContext),
                    ["operation"] = response,
                }
            );
        }

        return create && receipt.Code != OutcomeCodes.AlreadyExists ? Created(location, response) : Ok(response);
    }

    protected static ProfileKind ParseProfileKind(string role) =>
        role.ToLowerInvariant() switch
        {
            "student" => ProfileKind.Student,
            "teacher" => ProfileKind.Teacher,
            "administrator" => ProfileKind.Administrator,
            _ => throw new NotFoundException(ErrorCodes.NotFound, ErrorMessages.NotFound),
        };
}
