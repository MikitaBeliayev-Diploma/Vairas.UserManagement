namespace Vairas.UserManagement.Business.Options;

public sealed class ProfileAccessOptions
{
    public Guid[] PlatformOperatorIdentityIds { get; set; } = [];
    public string[] BootstrapWorkloads { get; set; } = [];
}
