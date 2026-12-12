using Microsoft.AspNetCore.Authorization;

namespace Vairas.UserManagement.Security;

public sealed record ProfileEntryRequirement(string? Scope = null) : IAuthorizationRequirement;
