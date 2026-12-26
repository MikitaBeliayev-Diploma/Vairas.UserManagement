namespace Vairas.UserManagement.Domain.Entities;

public sealed class StudentProfile
{
    public required Guid StudentId { get; init; }
    public required Guid UserId { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
