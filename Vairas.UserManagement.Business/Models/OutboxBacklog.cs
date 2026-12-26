namespace Vairas.UserManagement.Business.Models;

public sealed record OutboxBacklog(long Pending, DateTimeOffset? OldestAt);
