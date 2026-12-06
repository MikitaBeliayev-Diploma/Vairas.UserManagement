using Vairas.UserManagement.Business.Models;

namespace Vairas.UserManagement.Business.Commands;

/// <summary>Makes a user the first administrator of a school. Platform operators on a bootstrap workload only.</summary>
public sealed record BootstrapAdministratorCommand
{
    public required Guid OperationId { get; init; }
    public required Guid TargetUserId { get; init; }
    public required Guid SchoolId { get; init; }

    internal ProfileCommand ToProfileCommand() =>
        new()
        {
            OperationId = OperationId,
            Kind = ProfileCommandKind.BootstrapAdministrator,
            TargetUserId = TargetUserId,
            SchoolId = SchoolId,
        };
}
