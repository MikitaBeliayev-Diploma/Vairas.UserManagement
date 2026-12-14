namespace Vairas.UserManagement.Controllers;

/// <summary>
/// Common HTTP-level contract for MVC controllers: automatic model validation (converted to the VALIDATION_FAILED
/// problem by ExceptionHandlingConfiguration), binding-source inference and the helpers every controller shares.
/// Authorization stays on each controller.
/// </summary>
[ApiController]
public abstract class VairasApiBaseController : ControllerBase
{
    protected string CorrelationId => CorrelationMiddleware.GetId(HttpContext);

    /// <summary>The value of a claim of the authenticated caller, or null when the token does not carry it.</summary>
    protected string? ReadClaimValue(string claimType)
    {
        return User.FindFirst(claimType)?.Value;
    }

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
                title: ApiConstants.CommandRejectedTitle,
                extensions: new Dictionary<string, object?>
                {
                    [ApiConstants.ProblemCodeField] = receipt.Code,
                    [ApiConstants.ProblemCorrelationIdField] = CorrelationId,
                    [ApiConstants.ProblemOperationField] = response,
                }
            );
        }

        return create && receipt.Code != OutcomeCodes.AlreadyExists ? Created(location, response) : Ok(response);
    }

    protected static ProfileKind ParseProfileKind(string role)
    {
        return role.ToLowerInvariant() switch
        {
            "student" => ProfileKind.Student,
            "teacher" => ProfileKind.Teacher,
            "administrator" => ProfileKind.Administrator,
            _ => throw new NotFoundException(),
        };
    }
}
