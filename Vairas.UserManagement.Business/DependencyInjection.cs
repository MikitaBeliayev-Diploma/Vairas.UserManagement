namespace Vairas.UserManagement.Business;

public static class DependencyInjection
{
    /// <summary>Registers the business services, the command validator and the clock.</summary>
    public static IServiceCollection AddBusiness(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IProfileAuthorizationService, ProfileAuthorizationService>();
        services.AddScoped<IUserProfileService, UserProfileService>();
        services.AddScoped<IValidator<ProfileCommand>, ProfileCommandValidator>();
        return services;
    }
}
