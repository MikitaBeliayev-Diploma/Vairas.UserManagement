namespace Vairas.UserManagement.Constants;

/// <summary>Names of configuration sections and keys read by the host.</summary>
public static class ConfigurationConstants
{
    public const string ConnectionStringName = "UserManagement";

    public const string AuthenticationSection = "Authentication";
    public const string DependenciesSection = "Dependencies";
    public const string OutboxSection = "Outbox";
    public const string ProfileAccessSection = "ProfileAccess";

    public const string OtlpEndpointKey = "OTEL_EXPORTER_OTLP_ENDPOINT";
}
