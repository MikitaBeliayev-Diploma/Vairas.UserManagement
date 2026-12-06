using Vairas.UserManagement.Business.Models;

namespace Vairas.UserManagement.Security;

public interface IActorContextFactory
{
    Task<ActorContext> CreateAsync(HttpContext http, CancellationToken ct);
}
