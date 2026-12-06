using Vairas.UserManagement.Business.Models;

namespace Vairas.UserManagement.Business.Commands;

/// <summary>Creates the profile bound to the authenticated identity. A revision must not be supplied.</summary>
public sealed record CreateUserCommand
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
            Kind = ProfileCommandKind.CreateUser,
            FirstName = FirstName,
            LastName = LastName,
            EmailAddress = EmailAddress,
            PhoneNumber = PhoneNumber,
            ExpectedRevision = ExpectedRevision,
        };
}
