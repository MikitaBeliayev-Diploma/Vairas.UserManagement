namespace Vairas.UserManagement.Controllers.InternalProfiles.Requests;

/// <summary>Global deactivation of a user at a specific revision.</summary>
public sealed record DeactivateRequest
{
    public required long ExpectedRevision { get; init; }
    public string? Reason { get; init; }
}
