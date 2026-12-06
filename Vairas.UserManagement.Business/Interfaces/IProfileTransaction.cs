namespace Vairas.UserManagement.Business.Interfaces;

public interface IProfileTransaction : IAsyncDisposable
{
    Task CommitAsync(CancellationToken ct);
}
