namespace Vairas.UserManagement.Business.Models;

/// <summary>Why the actor may run a command: the recorded basis and, for staff roles, the School admission behind it.</summary>
internal sealed record CommandAuthority(string Basis, SchoolAuthorityResult? School);
