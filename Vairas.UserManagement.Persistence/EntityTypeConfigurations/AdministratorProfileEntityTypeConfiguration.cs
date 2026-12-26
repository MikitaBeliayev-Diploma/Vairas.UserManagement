namespace Vairas.UserManagement.Persistence.EntityTypeConfigurations;

public sealed class AdministratorProfileEntityTypeConfiguration()
    : RoleProfileEntityTypeConfiguration<AdministratorProfile>(
        AdministratorProfileMetadata.TableName,
        nameof(AdministratorProfile.AdministratorId),
        AdministratorProfileMetadata.PrimaryKeyName,
        AdministratorProfileMetadata.UserIdUniqueConstraint,
        AdministratorProfileMetadata.UserIdForeignKeyName
    );
