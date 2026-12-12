using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Persistence.Configurations;

public sealed class TeacherProfileConfiguration()
    : RoleProfileConfiguration<TeacherProfile>("teacher_profile", nameof(TeacherProfile.TeacherId));
