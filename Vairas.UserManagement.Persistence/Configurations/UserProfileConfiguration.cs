using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Persistence.Configurations;

public sealed class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.ToTable("user_profile", table =>
        {
            table.HasCheckConstraint(
                "um_nonblank_name",
                "length(trim(first_name)) > 0 AND length(trim(last_name)) > 0"
            );
            table.HasCheckConstraint("um_nonblank_email", "email_address IS NULL OR length(trim(email_address)) > 0");
            table.HasCheckConstraint("um_nonblank_phone", "phone_number IS NULL OR length(trim(phone_number)) > 0");
            table.HasCheckConstraint("um_profile_revision_time", "revision > 0 AND updated_at >= created_at");
        });
        builder.HasKey(x => x.UserId).HasName("user_profile_pkey");
        builder.HasIndex(x => x.IdentityId).IsUnique().HasDatabaseName("user_profile_identity_id_key");
        builder.Property(x => x.FirstName).HasMaxLength(100);
        builder.Property(x => x.LastName).HasMaxLength(100);
        builder.Property(x => x.EmailAddress).HasMaxLength(254);
        builder.Property(x => x.PhoneNumber).HasMaxLength(32);
        builder.Property(x => x.Revision).IsConcurrencyToken().HasDefaultValue(1L);
        builder.Property(x => x.Status).HasDefaultValue(UserStatus.Active);
    }
}
