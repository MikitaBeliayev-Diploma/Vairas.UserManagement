using Vairas.UserManagement.Business.Dtos;
using Vairas.UserManagement.Business.Interfaces;
using Vairas.UserManagement.Business.Models;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Tests;

/// <summary>In-memory stand-in for the repositories and the unit of work, with transactional copy-on-begin.</summary>
internal sealed class MemoryProfileStore
    : IUserProfileRepository,
        IRoleProfileRepository,
        IProfileOperationRepository,
        IOutboxRepository,
        IUnitOfWork
{
    private sealed class State
    {
        public readonly Dictionary<Guid, UserProfile> Users = [];
        public readonly Dictionary<(ProfileKind Kind, Guid UserId), Guid> Roles = [];
        public readonly Dictionary<Guid, ProfileOperation> Operations = [];
        public readonly List<OutboxMessage> Outbox = [];

        public State Clone()
        {
            var copy = new State();
            foreach (var user in Users.Values)
            {
                copy.Users.Add(
                    user.UserId,
                    new UserProfile
                    {
                        UserId = user.UserId,
                        IdentityId = user.IdentityId,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        EmailAddress = user.EmailAddress,
                        PhoneNumber = user.PhoneNumber,
                        Status = user.Status,
                        Revision = user.Revision,
                        CreatedAt = user.CreatedAt,
                        UpdatedAt = user.UpdatedAt,
                    }
                );
            }

            foreach (var pair in Roles)
            {
                copy.Roles.Add(pair.Key, pair.Value);
            }

            foreach (var pair in Operations)
            {
                copy.Operations.Add(pair.Key, pair.Value);
            }

            copy.Outbox.AddRange(Outbox);
            return copy;
        }
    }

    private State committed = new();
    private State? pending;
    private State Current => pending ?? committed;
    public IReadOnlyCollection<UserProfile> Users => committed.Users.Values;

    public Task<IReadOnlyList<PersonNameDto>> FindNamesAsync(IReadOnlyCollection<Guid> userIds, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<PersonNameDto>>(
            Current
                .Users.Values.Where(x => userIds.Contains(x.UserId))
                .Select(x => new PersonNameDto(
                    x.UserId,
                    x.FirstName,
                    x.LastName,
                    Current.Roles.TryGetValue((ProfileKind.Student, x.UserId), out var s) ? s : null,
                    Current.Roles.TryGetValue((ProfileKind.Teacher, x.UserId), out var t) ? t : null
                ))
                .ToList()
        );

    public IReadOnlyCollection<ProfileOperation> Operations => committed.Operations.Values;
    public IReadOnlyList<OutboxMessage> Outbox => committed.Outbox;
    public int Commits;
    public Exception? SaveError;
    public Action? OnBegin;
    public readonly List<string> Locks = [];

    public Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken ct)
    {
        if (pending is not null)
        {
            throw new InvalidOperationException("Concurrent fake transactions are not supported.");
        }

        OnBegin?.Invoke();
        pending = committed.Clone();
        return Task.FromResult<IUnitOfWorkTransaction>(new Transaction(this));
    }

    public Task LockAsync(string key, CancellationToken ct)
    {
        Locks.Add(key);
        return Task.CompletedTask;
    }

    Task<UserProfile?> IUserProfileRepository.FindByIdAsync(Guid id, CancellationToken ct) =>
        Task.FromResult(Current.Users.GetValueOrDefault(id));

    public Task<UserProfile?> FindByIdentityIdAsync(Guid identityId, CancellationToken ct) =>
        Task.FromResult(Current.Users.Values.SingleOrDefault(x => x.IdentityId == identityId));

    public Task<Guid?> FindIdAsync(ProfileKind kind, Guid userId, CancellationToken ct) =>
        Task.FromResult(Current.Roles.TryGetValue((kind, userId), out var id) ? (Guid?)id : null);

    public Task<RoleProfileDto?> FindAsync(ProfileKind kind, Guid profileId, CancellationToken ct)
    {
        var role = Current.Roles.SingleOrDefault(x => x.Key.Kind == kind && x.Value == profileId);
        return Task.FromResult(
            role.Equals(default(KeyValuePair<(ProfileKind, Guid), Guid>))
                ? null
                : new RoleProfileDto(
                    kind,
                    profileId,
                    role.Key.UserId,
                    Current.Users[role.Key.UserId].Status == UserStatus.Active
                )
        );
    }

    Task<ProfileOperation?> IProfileOperationRepository.FindByIdAsync(Guid id, CancellationToken ct) =>
        Task.FromResult(Current.Operations.GetValueOrDefault(id));

    public void Add(UserProfile profile) => Current.Users.Add(profile.UserId, profile);

    public void Update(UserProfile profile) => Current.Users[profile.UserId] = profile;

    public void Add(ProfileKind kind, Guid id, Guid userId, DateTimeOffset now) =>
        Current.Roles.Add((kind, userId), id);

    public void Add(ProfileOperation operation) => Current.Operations.Add(operation.OperationId, operation);

    public void Add(OutboxMessage message) => Current.Outbox.Add(message);

    public Task SaveChangesAsync(CancellationToken ct) =>
        SaveError is null ? Task.CompletedTask : Task.FromException(SaveError);

    // The outbox worker's side of the repository is exercised against PostgreSQL, not this fake.
    Task<OutboxBacklog> IOutboxRepository.GetBacklogAsync(CancellationToken ct) => throw new NotSupportedException();

    Task<OutboxMessage?> IOutboxRepository.ClaimAsync(TimeSpan lease, CancellationToken ct) =>
        throw new NotSupportedException();

    Task IOutboxRepository.CompleteAsync(Guid eventId, Guid leaseId, CancellationToken ct) =>
        throw new NotSupportedException();

    Task IOutboxRepository.FailAsync(
        Guid eventId,
        Guid leaseId,
        TimeSpan delay,
        string errorCode,
        CancellationToken ct
    ) => throw new NotSupportedException();

    private sealed class Transaction(MemoryProfileStore store) : IUnitOfWorkTransaction
    {
        public Task CommitAsync(CancellationToken ct)
        {
            store.committed = store.pending ?? throw new InvalidOperationException("No transaction.");
            store.pending = null;
            store.Commits++;
            return Task.CompletedTask;
        }

        public ValueTask DisposeAsync()
        {
            store.pending = null;
            return ValueTask.CompletedTask;
        }
    }
}
