namespace Vairas.UserManagement.Controllers.Profiles.Requests;

/// <summary>Role provisioning arguments; school and invitation are mandatory for staff roles.</summary>
public sealed record RoleRequest
{
    public Guid? SchoolId { get; init; }
    public Guid? InvitationId { get; init; }
}
