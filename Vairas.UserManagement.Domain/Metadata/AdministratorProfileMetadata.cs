namespace Vairas.UserManagement.Domain.Metadata;

public static class AdministratorProfileMetadata
{
    public const string TableName = "administrator_profile";
    public const string PrimaryKeyName = "administrator_profile_pkey";
    public const string UserIdUniqueConstraint = "administrator_profile_user_id_key";
    public const string UserIdForeignKeyName = "administrator_profile_user_id_fkey";
}
