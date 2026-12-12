using Vairas.UserManagement.Business.Interfaces;
using Vairas.UserManagement.Persistence;
using Vairas.UserManagement.Persistence.DataAccess;
using Vairas.UserManagement.Persistence.Repositories;

namespace Vairas.UserManagement.Configuration;

public static class ConfigureDatabase
{
    private const string LocalRuntimeConnection =
        "Host=localhost;Database=vairas_user_management;Username=v_user_management_runtime";

    public static IServiceCollection AddUserManagementDatabase(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var connection = configuration.GetConnectionString("UserManagement") ?? LocalRuntimeConnection;
        services.AddDbContext<VairasDbContext>(options => options.UseVairasPostgres(connection));
        services.AddScoped<IUserProfileRepository, UserProfileRepository>();
        services.AddScoped<IRoleProfileRepository, RoleProfileRepository>();
        services.AddScoped<IProfileOperationRepository, ProfileOperationRepository>();
        services.AddScoped<IOutboxRepository, OutboxRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}
