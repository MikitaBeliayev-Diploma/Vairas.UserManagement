using Vairas.UserManagement;
using Vairas.UserManagement.Business;
using Vairas.UserManagement.Configuration;
using Vairas.UserManagement.Domain.Constants;
using Vairas.UserManagement.Middleware;
using Vairas.UserManagement.Persistence;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.AddJsonLogging();

builder.Services.AddBusiness().AddPersistence(builder.Configuration).AddApi(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<CorrelationMiddleware>();
app.UseExceptionHandler();
app.UseStatusCodePages(context =>
    context.HttpContext.WriteProblemAsync(
        context.HttpContext.Response.StatusCode,
        ErrorCodes.HttpError,
        "The request could not be processed."
    )
);
app.UseAuthentication();
app.Use((http, next) => Vairas.Delegation.ReadPreviewDelegation.EnforceAsync(http, next, "user-management"));
app.UseAuthorization();
app.MapControllers();
app.MapOpenApiDocument();
app.MapServiceHealthChecks();
app.Run();

public partial class Program;
