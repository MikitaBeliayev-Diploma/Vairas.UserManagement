using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Vairas.UserManagement.Business.Interfaces;
using Vairas.UserManagement.Business.Models;
using Vairas.UserManagement.Business.Services;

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
