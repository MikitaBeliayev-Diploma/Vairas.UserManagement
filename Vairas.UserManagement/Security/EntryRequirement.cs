using Microsoft.AspNetCore.Authorization;

namespace Vairas.UserManagement.Security;

public sealed record EntryRequirement(string? Scope = null) : IAuthorizationRequirement;
