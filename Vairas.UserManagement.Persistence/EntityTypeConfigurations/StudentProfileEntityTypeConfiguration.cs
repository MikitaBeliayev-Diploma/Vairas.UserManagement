namespace Vairas.UserManagement.Persistence.EntityTypeConfigurations;

public sealed class StudentProfileEntityTypeConfiguration()
    : RoleProfileEntityTypeConfiguration<StudentProfile>(
        StudentProfileMetadata.TableName,
        nameof(StudentProfile.StudentId),
        StudentProfileMetadata.PrimaryKeyName,
        StudentProfileMetadata.UserIdUniqueConstraint,
        StudentProfileMetadata.UserIdForeignKeyName
    );
