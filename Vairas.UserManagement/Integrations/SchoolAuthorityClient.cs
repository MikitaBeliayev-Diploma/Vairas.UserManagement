namespace Vairas.UserManagement.Integrations;

public sealed class SchoolAuthorityClient(
    HttpClient http,
    IWorkloadTokenProvider tokens,
    IOptions<DependencyOptions> options
) : DependencyClient(http, tokens), ISchoolAuthorityClient
{
    public Task<SchoolAuthorityResult> ValidateAsync(SchoolAuthorityRequest request, CancellationToken ct)
    {
        return PostAsync<SchoolAuthorityRequest, SchoolAuthorityResult>(
            options.Value.SchoolBaseUrl,
            IntegrationConstants.ProfileProvisioningValidationPath,
            request,
            ct
        );
    }
}
