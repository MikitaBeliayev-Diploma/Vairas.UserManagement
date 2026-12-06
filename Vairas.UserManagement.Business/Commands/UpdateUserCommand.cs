using Vairas.UserManagement.Business.Models;

namespace Vairas.UserManagement.Business.Commands;

/// <summary>Replaces the caller's personal information at the expected revision.</summary>
public sealed record UpdateUserCommand
{
    public required Guid OperationId { get; init; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string? EmailAddress { get; init; }
    public string? PhoneNumber { get; init; }
    public long? ExpectedRevision { get; init; }

    internal ProfileCommand ToProfileCommand() =>
        new()
        {
            OperationId = OperationId,
            Kind = ProfileCommandKind.UpdateUser,
            FirstName = FirstName,
            LastName = LastName,
            EmailAddress = EmailAddress,
            PhoneNumber = PhoneNumber,
            ExpectedRevision = ExpectedRevision,
        };
}
