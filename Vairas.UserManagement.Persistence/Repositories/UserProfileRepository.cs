using Microsoft.EntityFrameworkCore;
using Vairas.UserManagement.Business.Dtos;
using Vairas.UserManagement.Business.Interfaces;
using Vairas.UserManagement.Business.Models;
using Vairas.UserManagement.Domain.Entities;
using Vairas.UserManagement.Persistence.DataAccess;

namespace Vairas.UserManagement.Persistence.Repositories;

public sealed class UserProfileRepository(VairasDbContext db) : IUserProfileRepository
{
    private static readonly string[] MutableProperties =
    [
        nameof(UserProfile.FirstName),
        nameof(UserProfile.LastName),
        nameof(UserProfile.EmailAddress),
        nameof(UserProfile.PhoneNumber),
        nameof(UserProfile.Status),
        nameof(UserProfile.Revision),
        nameof(UserProfile.UpdatedAt),
    ];

    public Task<UserProfile?> FindByIdAsync(Guid userId, CancellationToken ct) =>
        db.Users.AsNoTracking().SingleOrDefaultAsync(x => x.UserId == userId, ct);

    public Task<UserProfile?> FindByIdentityIdAsync(Guid identityId, CancellationToken ct) =>
        db.Users.AsNoTracking().SingleOrDefaultAsync(x => x.IdentityId == identityId, ct);

    public async Task<IReadOnlyList<PersonNameDto>> FindNamesAsync(
        IReadOnlyCollection<Guid> userIds,
        CancellationToken ct
    ) =>
        await (
            from user in db.Users.AsNoTracking()
            where userIds.Contains(user.UserId)
            select new PersonNameDto(
                user.UserId,
                user.FirstName,
                user.LastName,
                db.Students.Where(x => x.UserId == user.UserId).Select(x => (Guid?)x.StudentId).FirstOrDefault(),
                db.Teachers.Where(x => x.UserId == user.UserId).Select(x => (Guid?)x.TeacherId).FirstOrDefault()
            )
        ).ToListAsync(ct);

    public void Add(UserProfile profile) => db.Users.Add(profile);

    /// <summary>
    /// Profiles are read without tracking, so the changed one is attached here. The revision is the concurrency
    /// token: the update only matches the row that still has the revision the profile was read with.
    /// </summary>
    public void Update(UserProfile profile)
    {
        db.Users.Attach(profile);
        var entry = db.Entry(profile);
        foreach (var name in MutableProperties)
        {
            entry.Property(name).IsModified = true;
        }

        entry.Property(x => x.Revision).OriginalValue = profile.Revision - 1;
    }
}
