namespace Vairas.UserManagement.Domain.Metadata;

/// <summary>Limits and database names of <see cref="Entities.ProfileOperation"/>, shared by validation and mapping.</summary>
public static class ProfileOperationMetadata
{
    public const string TableName = "profile_operation";
    public const string PrimaryKeyName = "profile_operation_pkey";
    public const string TargetIndexName = "IX_profile_operation_target_kind_target_id_recorded_at";

    public const int ActorServiceMaxLength = 120;
    public const int AuthorityBasisMaxLength = 250;
    public const int CommandNameMaxLength = 80;
    public const int TargetKindMaxLength = 80;
    public const int RequestFingerprintLength = 64;
    public const int OutcomeCodeMaxLength = 80;

    /// <summary>Enforced by validation only: the column itself is unbounded text.</summary>
    public const int ReasonMaxLength = 1000;
}
