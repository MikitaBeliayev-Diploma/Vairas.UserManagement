using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Persistence.Configurations;

public sealed class AdministratorProfileConfiguration()
    : RoleProfileConfiguration<AdministratorProfile>(
        "administrator_profile",
        nameof(AdministratorProfile.AdministratorId)
    );
