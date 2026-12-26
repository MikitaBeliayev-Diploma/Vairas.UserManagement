namespace Vairas.UserManagement.Mappings;

/// <summary>The receipt of a recorded profile operation.</summary>
public static class ProfileOperationMappings
{
    public static OperationReceiptResponse ToResponse(this OperationReceiptDto receipt)
    {
        return new(
            receipt.OperationId,
            receipt.Outcome,
            receipt.Code,
            receipt.TargetKind,
            receipt.TargetId,
            receipt.ResultingRevision,
            receipt.RecordedAt
        );
    }
}
