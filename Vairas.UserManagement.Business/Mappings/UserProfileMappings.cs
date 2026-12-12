using Vairas.UserManagement.Business.Dtos;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Business.Mappings;

public static class UserProfileMappings
{
    public static UserDto ToDto(this UserProfile user) =>
        new(
            user.UserId,
            user.IdentityId,
            user.FirstName,
            user.LastName,
            user.EmailAddress,
            user.PhoneNumber,
            user.Status,
            user.Revision,
            user.CreatedAt,
            user.UpdatedAt
        );

    public static UserProfileDto ToProfileDto(
        this UserProfile user,
        Guid? studentId,
        Guid? teacherId,
        Guid? administratorId
    ) =>
        new(
            user.UserId,
            user.FirstName,
            user.LastName,
            user.EmailAddress,
            user.PhoneNumber,
            user.Status,
            user.Revision,
            user.CreatedAt,
            user.UpdatedAt,
            studentId,
            teacherId,
            administratorId
        );

    public static UserRoleProfilesDto ToRoleProfilesDto(
        this UserProfile user,
        Guid? studentId,
        Guid? teacherId,
        Guid? administratorId
    ) => new(user.UserId, user.Status, user.Revision, studentId, teacherId, administratorId);
}
