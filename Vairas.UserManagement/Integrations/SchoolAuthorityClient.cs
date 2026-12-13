namespace Vairas.UserManagement.Integrations;

public sealed class SchoolAuthorityClient(DependencyTransport transport, IOptions<DependencyOptions> options)
    : ISchoolAuthorityClient
{
    public Task<SchoolAuthorityResult> ValidateAsync(SchoolAuthorityRequest request, CancellationToken ct) =>
        transport.PostAsync<SchoolAuthorityRequest, SchoolAuthorityResult>(
            options.Value.SchoolBaseUrl,
            "internal/v1/profile-provisioning/validate",
            request,
            ct
        );
}
