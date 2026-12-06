using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Business.Interfaces;

public interface IEventPublisher
{
    Task PublishAsync(OutboxMessage message, CancellationToken ct);
}
