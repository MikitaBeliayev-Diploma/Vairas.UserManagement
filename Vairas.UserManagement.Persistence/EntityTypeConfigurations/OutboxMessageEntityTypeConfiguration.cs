namespace Vairas.UserManagement.Persistence.EntityTypeConfigurations;

public sealed class OutboxMessageEntityTypeConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable(OutboxMessageMetadata.TableName, table =>
        {
            table.HasCheckConstraint("outbox_version", "aggregate_version > 0 AND attempts >= 0");
            table.HasCheckConstraint("outbox_lease", "(lease_id IS NULL) = (leased_until IS NULL)");
        });
        builder.HasKey(x => x.EventId).HasName(OutboxMessageMetadata.PrimaryKeyName);
        builder.Property(x => x.Body).HasColumnType("jsonb");
        builder.Property(x => x.EventType).HasMaxLength(OutboxMessageMetadata.EventTypeMaxLength);
        builder.Property(x => x.CorrelationId).HasMaxLength(OutboxMessageMetadata.CorrelationIdMaxLength);
        builder.Property(x => x.TraceParent).HasMaxLength(OutboxMessageMetadata.TraceParentMaxLength);
        builder.Property(x => x.LastErrorCode).HasMaxLength(OutboxMessageMetadata.LastErrorCodeMaxLength);
        builder
            .HasIndex(x => new { x.NextAttemptAt, x.OccurredAt })
            .HasDatabaseName(OutboxMessageMetadata.DeliveryIndexName)
            .HasFilter("published_at IS NULL");
    }
}
