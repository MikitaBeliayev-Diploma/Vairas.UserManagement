using Vairas.UserManagement.Business.Models;

namespace Vairas.UserManagement.Business.Interfaces;

public interface IAuthSessionValidator
{
    Task<DateTimeOffset> ValidateAsync(ActorContext actor, CancellationToken ct);
}
