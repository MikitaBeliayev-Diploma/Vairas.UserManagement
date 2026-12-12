using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Persistence.Configurations;

public sealed class StudentProfileConfiguration()
    : RoleProfileConfiguration<StudentProfile>("student_profile", nameof(StudentProfile.StudentId));
