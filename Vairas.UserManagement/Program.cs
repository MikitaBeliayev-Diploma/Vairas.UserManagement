using Vairas.UserManagement;
using Vairas.UserManagement.Business;
using Vairas.UserManagement.Configuration;
using Vairas.UserManagement.Domain.Constants;
using Vairas.UserManagement.Middleware;
using Vairas.UserManagement.Persistence;

const string ConnectionStringName = "UserManagement";

var builder = WebApplication.CreateBuilder(args);
builder.Logging.AddJsonLogging();

var connectionString = builder.Configuration.GetConnectionString(ConnectionStringName)
    ?? throw new InvalidOperationException($"Connection string '{ConnectionStringName}' is not configured.");
builder.Services.AddBusiness().AddPersistence(connectionString).AddApi(builder.Configuration);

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
app.UseMiddleware<ReadPreviewDelegationMiddleware>();
app.UseAuthorization();
app.MapControllers();
app.MapOpenApiDocument();
app.MapServiceHealthChecks();
app.Run();

public partial class Program;
