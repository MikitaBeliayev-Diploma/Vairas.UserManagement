using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Business.Constants;

/// <summary>Names of the resources an operation can target, as recorded in the operation journal.</summary>
public static class TargetKinds
{
    public const string UserProfile = "UserProfile";

    public static string RoleProfile(ProfileKind kind) => $"{kind}Profile";
}
