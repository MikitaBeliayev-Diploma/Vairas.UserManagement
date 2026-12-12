using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Persistence.Configurations;

/// <summary>Shared mapping of the three role profiles: one row per user, bound to the user profile.</summary>
public abstract class RoleProfileConfiguration<TRole>(
    string tableName,
    string keyProperty,
    string primaryKeyName,
    string userIdUniqueConstraint,
    string userIdForeignKeyName
) : IEntityTypeConfiguration<TRole>
    where TRole : class
{
    private const string UserIdProperty = "UserId";

    public void Configure(EntityTypeBuilder<TRole> builder)
    {
        builder.ToTable(tableName);
        builder.HasKey(keyProperty).HasName(primaryKeyName);
        builder.HasIndex(UserIdProperty).IsUnique().HasDatabaseName(userIdUniqueConstraint);
        builder
            .HasOne<UserProfile>()
            .WithOne()
            .HasForeignKey<TRole>(UserIdProperty)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName(userIdForeignKeyName);
    }
}
