using Vairas.UserManagement.Business.Dtos;
using Vairas.UserManagement.Controllers.AssistantActor.Responses;
using Vairas.UserManagement.Controllers.Common.Responses;
using Vairas.UserManagement.Controllers.DocumentProfile.Responses;
using Vairas.UserManagement.Controllers.InternalProfiles.Responses;
using Vairas.UserManagement.Controllers.NotificationBinding.Responses;
using Vairas.UserManagement.Controllers.Profiles.Responses;

namespace Vairas.UserManagement.Mappings;

/// <summary>Business DTO to HTTP response. The response types own the JSON contract.</summary>
public static class ResponseMappings
{
    public static UserProfileResponse ToResponse(this UserProfileDto profile) =>
        new(
            profile.UserId,
            profile.FirstName,
            profile.LastName,
            profile.EmailAddress,
            profile.PhoneNumber,
            profile.Status,
            profile.Revision,
            profile.CreatedAt,
            profile.UpdatedAt,
            profile.StudentId,
            profile.TeacherId,
            profile.AdministratorId
        );

    public static AssistantActorResponse ToAssistantActorResponse(this UserProfileDto profile) =>
        new(profile.UserId, profile.Status.ToString(), profile.StudentId, profile.TeacherId, profile.AdministratorId);

    public static RoleProfileResponse ToResponse(this RoleProfileDto role) =>
        new(role.Kind, role.ProfileId, role.UserId, role.Active);

    public static UserRoleProfilesResponse ToResponse(this UserRoleProfilesDto profiles) =>
        new(
            profiles.UserId,
            profiles.Status,
            profiles.Revision,
            profiles.StudentId,
            profiles.TeacherId,
            profiles.AdministratorId
        );

    public static PersonNameResponse ToResponse(this PersonNameDto name) =>
        new(name.UserId, name.FirstName, name.LastName, name.StudentId, name.TeacherId);

    public static OperationReceiptResponse ToResponse(this OperationReceiptDto receipt) =>
        new(
            receipt.OperationId,
            receipt.Outcome,
            receipt.Code,
            receipt.TargetKind,
            receipt.TargetId,
            receipt.ResultingRevision,
            receipt.RecordedAt
        );

    public static UserStatusResponse ToStatusResponse(this UserDto user) => new(user.UserId, user.IsActive);

    public static UserContactResponse ToContactResponse(this UserDto user) => new(user.UserId, user.EmailAddress);

    public static DocumentProfileResponse ToDocumentProfileResponse(this UserDto user) =>
        new(user.UserId, user.FirstName, user.LastName, user.Revision);

    public static NotificationBindingResponse ToNotificationBindingResponse(this UserDto user) =>
        new(user.UserId, user.IdentityId, user.IsActive, user.Revision);
}
