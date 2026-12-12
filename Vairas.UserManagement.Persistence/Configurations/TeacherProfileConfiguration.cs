using Vairas.UserManagement.Domain.Entities;
using Vairas.UserManagement.Domain.Metadata;

namespace Vairas.UserManagement.Persistence.Configurations;

public sealed class TeacherProfileConfiguration()
    : RoleProfileConfiguration<TeacherProfile>(
        TeacherProfileMetadata.TableName,
        nameof(TeacherProfile.TeacherId),
        TeacherProfileMetadata.PrimaryKeyName,
        TeacherProfileMetadata.UserIdUniqueConstraint,
        TeacherProfileMetadata.UserIdForeignKeyName
    );
