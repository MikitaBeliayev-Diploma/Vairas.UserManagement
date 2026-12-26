namespace Vairas.UserManagement.Mappings;

/// <summary>Requests, DTOs and responses of the role profiles.</summary>
public static class RoleProfileMappings
{
    public static CreateRoleProfileCommand ToCommand(this RoleRequest request, Guid operationId, ProfileKind role)
    {
        return new()
        {
            OperationId = operationId,
            Role = role,
            SchoolId = request.SchoolId,
            InvitationId = request.InvitationId,
        };
    }

    public static BootstrapAdministratorCommand ToCommand(this BootstrapRequest request, Guid operationId, Guid userId)
    {
        return new()
        {
            OperationId = operationId,
            TargetUserId = userId,
            SchoolId = request.SchoolId,
        };
    }

    public static RoleProfileResponse ToResponse(this RoleProfileDto role)
    {
        return new(role.Kind, role.ProfileId, role.UserId, role.Active);
    }

    public static UserRoleProfilesResponse ToResponse(this UserRoleProfilesDto profiles)
    {
        return new(
            profiles.UserId,
            profiles.Status,
            profiles.Revision,
            profiles.StudentId,
            profiles.TeacherId,
            profiles.AdministratorId
        );
    }
}
