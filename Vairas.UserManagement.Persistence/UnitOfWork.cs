using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Vairas.UserManagement.Business.Interfaces;
using Vairas.UserManagement.Persistence.DataAccess;

namespace Vairas.UserManagement.Persistence;

public sealed class UnitOfWork(VairasDbContext db) : IUnitOfWork
{
    public async Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken ct) =>
        new Transaction(await db.Database.BeginTransactionAsync(ct));

    /// <summary>
    /// Takes a PostgreSQL advisory lock on a hash of the key. The lock belongs to the transaction and is released
    /// when it ends; EF Core has no equivalent, so this stays a raw statement.
    /// </summary>
    public async Task LockAsync(string key, CancellationToken ct)
    {
        if (db.Database.CurrentTransaction is null)
        {
            throw new InvalidOperationException("A transaction is required.");
        }

        var id = BinaryPrimitives.ReadInt64BigEndian(SHA256.HashData(Encoding.UTF8.GetBytes(key)));
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock({id})", ct);
    }

    public Task SaveChangesAsync(CancellationToken ct) =>
        DatabaseExceptionTranslator.GuardAsync(() => db.SaveChangesAsync(ct));

    private sealed class Transaction(IDbContextTransaction transaction) : IUnitOfWorkTransaction
    {
        public Task CommitAsync(CancellationToken ct) =>
            DatabaseExceptionTranslator.GuardAsync(() => transaction.CommitAsync(ct));

        public ValueTask DisposeAsync() => transaction.DisposeAsync();
    }
}
