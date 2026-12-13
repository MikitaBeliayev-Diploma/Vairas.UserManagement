namespace Vairas.UserManagement.Mappings;

/// <summary>Requests, DTOs and responses of the user profile.</summary>
public static class UserProfileMappings
{
    public static CreateUserCommand ToCreateCommand(this ProfileRequest request, Guid operationId) =>
        new()
        {
            OperationId = operationId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            EmailAddress = request.EmailAddress,
            PhoneNumber = request.PhoneNumber,
            ExpectedRevision = request.ExpectedRevision,
        };

    public static UpdateUserCommand ToUpdateCommand(this ProfileRequest request, Guid operationId) =>
        new()
        {
            OperationId = operationId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            EmailAddress = request.EmailAddress,
            PhoneNumber = request.PhoneNumber,
            ExpectedRevision = request.ExpectedRevision,
        };

    public static DeactivateUserCommand ToCommand(this DeactivateRequest request, Guid operationId, Guid userId) =>
        new()
        {
            OperationId = operationId,
            TargetUserId = userId,
            ExpectedRevision = request.ExpectedRevision,
            Reason = request.Reason,
        };

    /// <summary>The assistant acts for a user whose identity and session an owner workload has already verified.</summary>
    public static ActorContext ToActorContext(this AssistantActorRequest request, string correlationId) =>
        new(request.IdentityId, request.SessionId, null, OperationChannel.MCP, correlationId, null);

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

    public static PersonNameResponse ToResponse(this PersonNameDto name) =>
        new(name.UserId, name.FirstName, name.LastName, name.StudentId, name.TeacherId);

    public static UserStatusResponse ToStatusResponse(this UserDto user) => new(user.UserId, user.IsActive);

    public static UserContactResponse ToContactResponse(this UserDto user) => new(user.UserId, user.EmailAddress);

    public static DocumentProfileResponse ToDocumentProfileResponse(this UserDto user) =>
        new(user.UserId, user.FirstName, user.LastName, user.Revision);

    public static NotificationBindingResponse ToNotificationBindingResponse(this UserDto user) =>
        new(user.UserId, user.IdentityId, user.IsActive, user.Revision);
}
