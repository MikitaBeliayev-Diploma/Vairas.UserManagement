namespace Vairas.UserManagement.Domain.Metadata;

public static class StudentProfileMetadata
{
    public const string TableName = "student_profile";
    public const string PrimaryKeyName = "student_profile_pkey";
    public const string UserIdUniqueConstraint = "student_profile_user_id_key";
    public const string UserIdForeignKeyName = "student_profile_user_id_fkey";
}
