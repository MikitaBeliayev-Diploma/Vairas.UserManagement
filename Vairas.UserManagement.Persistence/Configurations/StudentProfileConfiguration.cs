using Vairas.UserManagement.Domain.Entities;
using Vairas.UserManagement.Domain.Metadata;

namespace Vairas.UserManagement.Persistence.Configurations;

public sealed class StudentProfileConfiguration()
    : RoleProfileConfiguration<StudentProfile>(
        StudentProfileMetadata.TableName,
        nameof(StudentProfile.StudentId),
        StudentProfileMetadata.PrimaryKeyName,
        StudentProfileMetadata.UserIdUniqueConstraint,
        StudentProfileMetadata.UserIdForeignKeyName
    );
