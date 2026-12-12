using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vairas.UserManagement.Domain.Entities;
using Vairas.UserManagement.Domain.Metadata;

namespace Vairas.UserManagement.Persistence.Configurations;

public sealed class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.ToTable(UserProfileMetadata.TableName, table =>
        {
            table.HasCheckConstraint(
                "um_nonblank_name",
                "length(trim(first_name)) > 0 AND length(trim(last_name)) > 0"
            );
            table.HasCheckConstraint("um_nonblank_email", "email_address IS NULL OR length(trim(email_address)) > 0");
            table.HasCheckConstraint("um_nonblank_phone", "phone_number IS NULL OR length(trim(phone_number)) > 0");
            table.HasCheckConstraint("um_profile_revision_time", "revision > 0 AND updated_at >= created_at");
        });
        builder.HasKey(x => x.UserId).HasName(UserProfileMetadata.PrimaryKeyName);
        builder.HasIndex(x => x.IdentityId).IsUnique().HasDatabaseName(UserProfileMetadata.IdentityIdUniqueConstraint);
        builder.Property(x => x.FirstName).HasMaxLength(UserProfileMetadata.FirstNameMaxLength);
        builder.Property(x => x.LastName).HasMaxLength(UserProfileMetadata.LastNameMaxLength);
        builder.Property(x => x.EmailAddress).HasMaxLength(UserProfileMetadata.EmailAddressMaxLength);
        builder.Property(x => x.PhoneNumber).HasMaxLength(UserProfileMetadata.PhoneNumberMaxLength);
        builder.Property(x => x.Revision).IsConcurrencyToken().HasDefaultValue(1L);
        builder.Property(x => x.Status).HasDefaultValue(UserStatus.Active);
    }
}
