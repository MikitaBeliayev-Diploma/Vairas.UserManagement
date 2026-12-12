using System.Text.Json;
using System.Text.Json.Serialization;
using Vairas.UserManagement.Business.Models;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Business.Events;

/// <summary>Builds the outbox message announcing that a user was deactivated.</summary>
public static class UserDeactivatedEventFactory
{
    private const string EventType = "UserDeactivated";
    private const string Producer = "user";
    private const int EventVersion = 1;

    private static readonly JsonSerializerOptions Json = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public static OutboxMessage Create(
        UserProfile user,
        Guid operationId,
        ActorContext actor,
        DateTimeOffset deactivatedAt
    )
    {
        var eventId = Guid.NewGuid();
        var headers = new IntegrationEventHeaders(
            eventId,
            EventType,
            EventVersion,
            deactivatedAt,
            Producer,
            actor.CorrelationId,
            operationId.ToString(),
            user.UserId,
            user.Revision,
            actor.TraceParent
        );
        var payload = new UserDeactivatedPayload(user.UserId, deactivatedAt);
        return new()
        {
            EventId = eventId,
            AggregateId = user.UserId,
            AggregateVersion = user.Revision,
            EventType = EventType,
            Body = JsonSerializer.Serialize(new IntegrationEvent<UserDeactivatedPayload>(headers, payload), Json),
            CorrelationId = actor.CorrelationId,
            TraceParent = actor.TraceParent,
            OccurredAt = deactivatedAt,
            NextAttemptAt = deactivatedAt,
        };
    }
}
