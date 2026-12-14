namespace Vairas.UserManagement.Domain.Metadata;

public static class OutboxMessageMetadata
{
    public const string TableName = "outbox_message";

    public const int EventTypeMaxLength = 80;
    public const int CorrelationIdMaxLength = 128;
    public const int TraceParentMaxLength = 128;
    public const int LastErrorCodeMaxLength = 80;
}
