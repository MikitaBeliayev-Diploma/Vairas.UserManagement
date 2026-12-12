using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Vairas.UserManagement.Business.Interfaces;
using Vairas.UserManagement.Persistence.DataAccess;
using Vairas.UserManagement.Persistence.Repositories;

namespace Vairas.UserManagement.Persistence;

public static class DependencyInjection
{
    private const string ConnectionName = "UserManagement";
    private const string LocalRuntimeConnection =
        "Host=localhost;Database=vairas_user_management;Username=v_user_management_runtime";

    /// <summary>Registers the database context, the repositories and the unit of work.</summary>
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connection = configuration.GetConnectionString(ConnectionName) ?? LocalRuntimeConnection;
        services.AddDbContext<VairasDbContext>(options => options.UseVairasPostgres(connection));
        services.AddScoped<IUserProfileRepository, UserProfileRepository>();
        services.AddScoped<IRoleProfileRepository, RoleProfileRepository>();
        services.AddScoped<IProfileOperationRepository, ProfileOperationRepository>();
        services.AddScoped<IOutboxRepository, OutboxRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}
