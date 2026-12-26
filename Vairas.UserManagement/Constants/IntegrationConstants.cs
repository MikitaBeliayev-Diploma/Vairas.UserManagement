namespace Vairas.UserManagement.Constants;

/// <summary>Outgoing calls to other services: the HTTP client they share and the routes that are called.</summary>
public static class IntegrationConstants
{
    public const string DependenciesClientName = "dependencies";
    public static readonly TimeSpan DependencyTimeout = TimeSpan.FromSeconds(5);

    public const string SessionValidationPath = "internal/v1/sessions/validate";
    public const string ProfileProvisioningValidationPath = "internal/v1/profile-provisioning/validate";
}
