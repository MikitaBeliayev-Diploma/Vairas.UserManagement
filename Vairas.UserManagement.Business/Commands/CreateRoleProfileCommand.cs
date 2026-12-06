using Vairas.UserManagement.Business.Models;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Business.Commands;

/// <summary>
/// Creates or reuses the caller's role profile. Staff roles need a school and an invitation;
/// a student profile takes neither.
/// </summary>
public sealed record CreateRoleProfileCommand
{
    public required Guid OperationId { get; init; }
    public required ProfileKind Role { get; init; }
    public Guid? SchoolId { get; init; }
    public Guid? InvitationId { get; init; }

    internal ProfileCommand ToProfileCommand() =>
        new()
        {
            OperationId = OperationId,
            Kind = Role switch
            {
                ProfileKind.Student => ProfileCommandKind.CreateStudent,
                ProfileKind.Teacher => ProfileCommandKind.CreateTeacher,
                _ => ProfileCommandKind.CreateAdministrator,
            },
            SchoolId = SchoolId,
            InvitationId = InvitationId,
        };
}
