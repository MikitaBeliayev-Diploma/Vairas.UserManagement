using System.Text.Json.Serialization;

namespace Vairas.UserManagement.Business.Events;

public sealed record IntegrationEventHeaders(
    [property: JsonPropertyName("eventId")] Guid EventId,
    [property: JsonPropertyName("eventType")] string EventType,
    [property: JsonPropertyName("eventVersion")] int EventVersion,
    [property: JsonPropertyName("occurredAt")] DateTimeOffset OccurredAt,
    [property: JsonPropertyName("producer")] string Producer,
    [property: JsonPropertyName("correlationId")] string CorrelationId,
    [property: JsonPropertyName("causationId")] string CausationId,
    [property: JsonPropertyName("aggregateId")] Guid AggregateId,
    [property: JsonPropertyName("aggregateVersion")] long AggregateVersion,
    [property: JsonPropertyName("traceparent")] string? TraceParent
);
