using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Persistence.Configurations;

/// <summary>Shared mapping of the three role profiles: one row per user, bound to the user profile.</summary>
public abstract class RoleProfileConfiguration<TRole>(string table, string key) : IEntityTypeConfiguration<TRole>
    where TRole : class
{
    public void Configure(EntityTypeBuilder<TRole> builder)
    {
        builder.ToTable(table);
        builder.HasKey(key).HasName(table + "_pkey");
        builder.HasIndex("UserId").IsUnique().HasDatabaseName(table + "_user_id_key");
        builder
            .HasOne<UserProfile>()
            .WithOne()
            .HasForeignKey<TRole>("UserId")
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName(table + "_user_id_fkey");
    }
}
