namespace Vairas.UserManagement.Domain.Metadata;

public static class TeacherProfileMetadata
{
    public const string TableName = "teacher_profile";
    public const string PrimaryKeyName = "teacher_profile_pkey";
    public const string UserIdUniqueConstraint = "teacher_profile_user_id_key";
    public const string UserIdForeignKeyName = "teacher_profile_user_id_fkey";
}
