namespace Vairas.UserManagement.Integrations;

public interface IWorkloadTokenProvider
{
    Task<string> GetAsync(CancellationToken ct);
}
