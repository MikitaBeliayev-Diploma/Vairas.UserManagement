using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Persistence.Configurations;

public sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("outbox_message", table =>
        {
            table.HasCheckConstraint("outbox_version", "aggregate_version > 0 AND attempts >= 0");
            table.HasCheckConstraint("outbox_lease", "(lease_id IS NULL) = (leased_until IS NULL)");
        });
        builder.HasKey(x => x.EventId);
        builder.Property(x => x.Body).HasColumnType("jsonb");
        builder.Property(x => x.EventType).HasMaxLength(80);
        builder.Property(x => x.CorrelationId).HasMaxLength(128);
        builder.Property(x => x.TraceParent).HasMaxLength(128);
        builder.Property(x => x.LastErrorCode).HasMaxLength(80);
        builder.HasIndex(x => new { x.NextAttemptAt, x.OccurredAt }).HasFilter("published_at IS NULL");
    }
}
