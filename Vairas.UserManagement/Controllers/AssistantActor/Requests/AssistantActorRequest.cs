namespace Vairas.UserManagement.Controllers.AssistantActor.Requests;

/// <summary>Exact identity/session supplied by a locally authenticated owner workload.</summary>
public sealed record AssistantActorRequest(Guid IdentityId, Guid SessionId);
