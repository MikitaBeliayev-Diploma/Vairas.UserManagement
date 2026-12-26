namespace Vairas.UserManagement.Constants;

/// <summary>Names under which the service reports traces and metrics.</summary>
public static class TelemetryConstants
{
    public const string ServiceName = "vairas-user-management";
    public const string SourceName = "Vairas.UserManagement";
    public const string ServiceBusSource = "Azure.Messaging.ServiceBus.*";

    public const string OutboxPublishActivity = "outbox.publish";
    public const string MessageIdTag = "messaging.message.id";

    public const string OutboxPublishedCounter = "outbox.published";
    public const string OutboxFailuresCounter = "outbox.failures";
    public const string OutboxPendingGauge = "outbox.pending";
    public const string OutboxOldestSecondsGauge = "outbox.oldest.seconds";
}
