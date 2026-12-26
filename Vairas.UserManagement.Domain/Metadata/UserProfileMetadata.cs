namespace Vairas.UserManagement.Domain.Metadata;

/// <summary>Limits and database names of <see cref="Entities.UserProfile"/>, shared by validation and mapping.</summary>
public static class UserProfileMetadata
{
    public const string TableName = "user_profile";
    public const string PrimaryKeyName = "user_profile_pkey";
    public const string IdentityIdUniqueConstraint = "user_profile_identity_id_key";

    public const int FirstNameMaxLength = 100;
    public const int LastNameMaxLength = 100;
    public const int EmailAddressMaxLength = 254;
    public const int PhoneNumberMaxLength = 32;
}
