namespace Vairas.UserManagement.Controllers.InternalProfiles.Requests;

/// <summary>Users whose display names are requested; 1 to 500 distinct identifiers.</summary>
public sealed record UserNamesRequest(Guid[] UserIds);
