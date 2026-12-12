using Microsoft.AspNetCore.Authorization;

namespace Vairas.UserManagement.Security.Authorization;

public sealed record ProfileEntryRequirement(string? Scope = null) : IAuthorizationRequirement;
