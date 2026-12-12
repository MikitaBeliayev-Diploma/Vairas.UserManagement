using Microsoft.Extensions.DependencyInjection;
using Vairas.UserManagement.Business.Interfaces;
using Vairas.UserManagement.Persistence.DataAccess;
using Vairas.UserManagement.Persistence.Repositories;

namespace Vairas.UserManagement.Persistence;

public static class DependencyInjection
{
    /// <summary>Registers the database context, the repositories and the unit of work.</summary>
    public static IServiceCollection AddPersistence(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<VairasDbContext>(options => options.UseVairasPostgres(connectionString));
        services.AddScoped<IUserProfileRepository, UserProfileRepository>();
        services.AddScoped<IRoleProfileRepository, RoleProfileRepository>();
        services.AddScoped<IProfileOperationRepository, ProfileOperationRepository>();
        services.AddScoped<IOutboxRepository, OutboxRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}
