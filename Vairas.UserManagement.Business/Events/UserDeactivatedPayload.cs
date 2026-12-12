using System.Text.Json.Serialization;

namespace Vairas.UserManagement.Business.Events;

public sealed record UserDeactivatedPayload(
    [property: JsonPropertyName("userId")] Guid UserId,
    [property: JsonPropertyName("deactivatedAt")] DateTimeOffset DeactivatedAt
);
