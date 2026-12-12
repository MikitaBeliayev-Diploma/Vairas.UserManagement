namespace Vairas.UserManagement.Security.Authorization;

/// <summary>Names of the authorization policies. A workload policy is named after the token scope it requires.</summary>
public static class AuthorizationPolicies
{
    /// <summary>A signed-in user calling through the gateway.</summary>
    public const string ProfileEntry = "ProfileEntry";

    public const string StatusRead = "profiles.status.read";
    public const string ContactRead = "profiles.contact.read";
    public const string DocumentsRead = "profiles.documents.read";
    public const string NamesRead = "profiles.names.read";
    public const string BindingRead = "profiles.binding.read";
    public const string Deactivate = "profiles.deactivate";
    public const string Bootstrap = "profiles.bootstrap";

    public static readonly IReadOnlyList<string> WorkloadScopes =
    [
        StatusRead,
        ContactRead,
        DocumentsRead,
        NamesRead,
        BindingRead,
        Deactivate,
        Bootstrap,
    ];
}
