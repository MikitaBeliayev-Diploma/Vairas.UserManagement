using Vairas.UserManagement.Domain.Entities;
using Vairas.UserManagement.Domain.Metadata;

namespace Vairas.UserManagement.Persistence.Configurations;

public sealed class AdministratorProfileConfiguration()
    : RoleProfileConfiguration<AdministratorProfile>(
        AdministratorProfileMetadata.TableName,
        nameof(AdministratorProfile.AdministratorId),
        AdministratorProfileMetadata.PrimaryKeyName,
        AdministratorProfileMetadata.UserIdUniqueConstraint,
        AdministratorProfileMetadata.UserIdForeignKeyName
    );
