namespace Vairas.UserManagement.Persistence;

internal sealed class UnitOfWorkTransaction(IDbContextTransaction transaction) : IUnitOfWorkTransaction
{
    public Task CommitAsync(CancellationToken ct) =>
        DatabaseExceptionTranslator.GuardAsync(() => transaction.CommitAsync(ct));

    public ValueTask DisposeAsync() => transaction.DisposeAsync();
}
