using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Business.Dtos;

/// <summary>A user profile as other services may read it, without the role identifiers.</summary>
public sealed record UserDto(
    Guid UserId,
    Guid IdentityId,
    string FirstName,
    string LastName,
    string? EmailAddress,
    string? PhoneNumber,
    UserStatus Status,
    long Revision,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
)
{
    public bool IsActive => Status == UserStatus.Active;
}
