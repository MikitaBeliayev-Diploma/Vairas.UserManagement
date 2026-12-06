using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Business.Models;

/// <summary>What a profile operation decided; recorded in the operation journal and returned as the receipt.</summary>
internal sealed record CommandOutcome(
    OperationOutcome Outcome,
    string Code,
    string TargetKind,
    Guid TargetId,
    long? ResultingRevision
);
