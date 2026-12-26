namespace Vairas.UserManagement.Persistence.EntityTypeConfigurations;

public sealed class TeacherProfileEntityTypeConfiguration()
    : RoleProfileEntityTypeConfiguration<TeacherProfile>(
        TeacherProfileMetadata.TableName,
        nameof(TeacherProfile.TeacherId),
        TeacherProfileMetadata.PrimaryKeyName,
        TeacherProfileMetadata.UserIdUniqueConstraint,
        TeacherProfileMetadata.UserIdForeignKeyName
    );
