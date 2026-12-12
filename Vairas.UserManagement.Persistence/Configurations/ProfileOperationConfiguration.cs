using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vairas.UserManagement.Domain.Entities;
using Vairas.UserManagement.Domain.Metadata;

namespace Vairas.UserManagement.Persistence.Configurations;

public sealed class ProfileOperationConfiguration : IEntityTypeConfiguration<ProfileOperation>
{
    public void Configure(EntityTypeBuilder<ProfileOperation> builder)
    {
        builder.ToTable(ProfileOperationMetadata.TableName, table =>
        {
            table.HasCheckConstraint(
                "um_accountable_actor",
                "actor_user_id IS NOT NULL OR (actor_service IS NOT NULL AND length(trim(actor_service)) > 0)"
            );
            table.HasCheckConstraint("um_expected_revision", "expected_revision IS NULL OR expected_revision > 0");
            table.HasCheckConstraint("um_result_revision", "resulting_revision IS NULL OR resulting_revision > 0");
            table.HasCheckConstraint(
                "um_operation_basis",
                "length(request_fingerprint) = 64 AND length(trim(authority_basis)) > 0 AND length(trim(command_name)) > 0 AND length(trim(target_kind)) > 0 AND length(trim(outcome_code)) > 0"
            );
            table.HasCheckConstraint("um_confirmation_pair", "(confirmation_id IS NULL) = (confirmed_at IS NULL)");
            table.HasCheckConstraint(
                "um_mcp_write_confirmation",
                "channel <> 'mcp' OR outcome <> 'applied' OR confirmation_id IS NOT NULL"
            );
        });
        builder.HasKey(x => x.OperationId).HasName(ProfileOperationMetadata.PrimaryKeyName);
        builder.HasIndex(x => new
        {
            x.TargetKind,
            x.TargetId,
            x.RecordedAt,
        });
        builder.Property(x => x.ActorService).HasMaxLength(ProfileOperationMetadata.ActorServiceMaxLength);
        builder.Property(x => x.AuthorityBasis).HasMaxLength(ProfileOperationMetadata.AuthorityBasisMaxLength);
        builder.Property(x => x.CommandName).HasMaxLength(ProfileOperationMetadata.CommandNameMaxLength);
        builder.Property(x => x.TargetKind).HasMaxLength(ProfileOperationMetadata.TargetKindMaxLength);
        builder.Property(x => x.RequestFingerprint).HasMaxLength(ProfileOperationMetadata.RequestFingerprintLength);
        builder.Property(x => x.OutcomeCode).HasMaxLength(ProfileOperationMetadata.OutcomeCodeMaxLength);
    }
}
