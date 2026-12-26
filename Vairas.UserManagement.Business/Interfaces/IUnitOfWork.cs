namespace Vairas.UserManagement.Business.Interfaces;

/// <summary>One database transaction across the repositories.</summary>
public interface IUnitOfWork
{
    Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken ct);

    /// <summary>Serializes work on a key until the current transaction ends.</summary>
    Task LockAsync(string key, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}
