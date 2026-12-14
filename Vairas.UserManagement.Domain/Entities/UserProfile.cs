namespace Vairas.UserManagement.Domain.Entities;

public sealed class UserProfile
{
    public required Guid UserId { get; init; }
    public required Guid IdentityId { get; init; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string? EmailAddress { get; set; }
    public string? PhoneNumber { get; set; }
    public UserStatus Status { get; set; } = UserStatus.Active;
    public long Revision { get; set; } = 1;
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; set; }

    public bool IsActive => Status == UserStatus.Active;

    /// <summary>Replaces the personal information and moves the profile to its next revision.</summary>
    public void ChangePersonalInformation(
        string firstName,
        string lastName,
        string? emailAddress,
        string? phoneNumber,
        DateTimeOffset changedAt
    )
    {
        FirstName = firstName;
        LastName = lastName;
        EmailAddress = emailAddress;
        PhoneNumber = phoneNumber;
        Touch(changedAt);
    }

    /// <summary>Deactivates an active profile. Returns false, changing nothing, when it is already inactive.</summary>
    public bool Deactivate(DateTimeOffset deactivatedAt)
    {
        if (!IsActive)
        {
            return false;
        }

        Status = UserStatus.Inactive;
        Touch(deactivatedAt);
        return true;
    }

    private void Touch(DateTimeOffset changedAt)
    {
        Revision++;
        UpdatedAt = changedAt;
    }
}
