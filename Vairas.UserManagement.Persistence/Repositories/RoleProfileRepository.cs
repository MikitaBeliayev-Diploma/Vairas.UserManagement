using Microsoft.EntityFrameworkCore;
using Vairas.UserManagement.Business.Dtos;
using Vairas.UserManagement.Business.Interfaces;
using Vairas.UserManagement.Business.Models;
using Vairas.UserManagement.Domain.Entities;
using Vairas.UserManagement.Persistence.DataAccess;

namespace Vairas.UserManagement.Persistence.Repositories;

public sealed class RoleProfileRepository(VairasDbContext db) : IRoleProfileRepository
{
    public Task<Guid?> FindIdAsync(ProfileKind kind, Guid userId, CancellationToken ct) =>
        kind switch
        {
            ProfileKind.Student => db
                .Students.Where(x => x.UserId == userId)
                .Select(x => (Guid?)x.StudentId)
                .SingleOrDefaultAsync(ct),
            ProfileKind.Teacher => db
                .Teachers.Where(x => x.UserId == userId)
                .Select(x => (Guid?)x.TeacherId)
                .SingleOrDefaultAsync(ct),
            ProfileKind.Administrator => db
                .Administrators.Where(x => x.UserId == userId)
                .Select(x => (Guid?)x.AdministratorId)
                .SingleOrDefaultAsync(ct),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
        };

    public Task<RoleProfileDto?> FindAsync(ProfileKind kind, Guid profileId, CancellationToken ct) =>
        kind switch
        {
            ProfileKind.Student => (
                from role in db.Students
                join user in db.Users on role.UserId equals user.UserId
                where role.StudentId == profileId
                select new RoleProfileDto(kind, profileId, user.UserId, user.Status == UserStatus.Active)
            ).SingleOrDefaultAsync(ct),
            ProfileKind.Teacher => (
                from role in db.Teachers
                join user in db.Users on role.UserId equals user.UserId
                where role.TeacherId == profileId
                select new RoleProfileDto(kind, profileId, user.UserId, user.Status == UserStatus.Active)
            ).SingleOrDefaultAsync(ct),
            ProfileKind.Administrator => (
                from role in db.Administrators
                join user in db.Users on role.UserId equals user.UserId
                where role.AdministratorId == profileId
                select new RoleProfileDto(kind, profileId, user.UserId, user.Status == UserStatus.Active)
            ).SingleOrDefaultAsync(ct),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
        };

    public void Add(ProfileKind kind, Guid profileId, Guid userId, DateTimeOffset createdAt)
    {
        switch (kind)
        {
            case ProfileKind.Student:
                db.Students.Add(
                    new()
                    {
                        StudentId = profileId,
                        UserId = userId,
                        CreatedAt = createdAt,
                    }
                );
                break;
            case ProfileKind.Teacher:
                db.Teachers.Add(
                    new()
                    {
                        TeacherId = profileId,
                        UserId = userId,
                        CreatedAt = createdAt,
                    }
                );
                break;
            case ProfileKind.Administrator:
                db.Administrators.Add(
                    new()
                    {
                        AdministratorId = profileId,
                        UserId = userId,
                        CreatedAt = createdAt,
                    }
                );
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(kind), kind, null);
        }
    }
}
