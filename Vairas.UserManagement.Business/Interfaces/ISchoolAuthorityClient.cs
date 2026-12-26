namespace Vairas.UserManagement.Business.Interfaces;

public interface ISchoolAuthorityClient
{
    Task<SchoolAuthorityResult> ValidateAsync(SchoolAuthorityRequest request, CancellationToken ct);
}
