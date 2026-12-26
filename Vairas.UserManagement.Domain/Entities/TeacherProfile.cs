namespace Vairas.UserManagement.Domain.Entities;

public sealed class TeacherProfile
{
    public required Guid TeacherId { get; init; }
    public required Guid UserId { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
