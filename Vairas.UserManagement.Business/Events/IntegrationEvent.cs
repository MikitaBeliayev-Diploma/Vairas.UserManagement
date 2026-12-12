using System.Text.Json.Serialization;

namespace Vairas.UserManagement.Business.Events;

/// <summary>Envelope of an event published to other services. Property names and their order are part of the contract.</summary>
public sealed record IntegrationEvent<TPayload>(
    [property: JsonPropertyName("headers")] IntegrationEventHeaders Headers,
    [property: JsonPropertyName("payload")] TPayload Payload
);
