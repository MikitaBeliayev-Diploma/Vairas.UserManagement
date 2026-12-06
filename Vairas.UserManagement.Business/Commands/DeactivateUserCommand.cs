using Vairas.UserManagement.Business.Models;

namespace Vairas.UserManagement.Business.Commands;

/// <summary>Globally deactivates a user at the expected revision. Platform operators only.</summary>
public sealed record DeactivateUserCommand
{
    public required Guid OperationId { get; init; }
    public required Guid TargetUserId { get; init; }
    public long? ExpectedRevision { get; init; }
    public string? Reason { get; init; }

    internal ProfileCommand ToProfileCommand() =>
        new()
        {
            OperationId = OperationId,
            Kind = ProfileCommandKind.Deactivate,
            TargetUserId = TargetUserId,
            ExpectedRevision = ExpectedRevision,
            Reason = Reason,
        };
}
