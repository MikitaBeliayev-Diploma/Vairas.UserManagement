namespace Vairas.UserManagement.Domain.Entities;

public sealed class AdministratorProfile
{
    public required Guid AdministratorId { get; init; }
    public required Guid UserId { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
