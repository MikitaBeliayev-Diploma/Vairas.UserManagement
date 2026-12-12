namespace Vairas.UserManagement.Responses;

/// <summary>Minimal identity fields for a specifically allowlisted document workload.</summary>
public sealed record DocumentProfileResponse(Guid UserId, string FirstName, string LastName, long Revision);
