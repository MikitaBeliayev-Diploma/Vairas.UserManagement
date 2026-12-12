using Vairas.UserManagement.Business.Dtos;
using Vairas.UserManagement.Business.Models;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Business.Mappings;

public static class ProfileOperationMappings
{
    /// <summary>The journal entry of a command that was just decided.</summary>
    internal static ProfileOperation ToOperation(
        this ProfileCommandContext context,
        string fingerprint,
        CommandOutcome outcome
    ) =>
        new()
        {
            OperationId = context.Command.OperationId,
            ActorUserId = context.CurrentActor?.UserId ?? context.UserId,
            ActorService = context.Actor.Workload,
            RequestingSchoolId = context.Command.SchoolId,
            AuthorityBasis = context.Authority.Basis,
            Channel = context.Actor.Channel,
            CommandName = context.Command.Kind.ToString(),
            TargetKind = outcome.TargetKind,
            TargetId = outcome.TargetId,
            ExpectedRevision = context.Command.ExpectedRevision,
            ResultingRevision = outcome.ResultingRevision,
            RequestFingerprint = fingerprint,
            Outcome = outcome.Outcome,
            OutcomeCode = outcome.Code,
            RecordedAt = context.Now,
            Reason = context.Command.Reason,
        };

    public static OperationReceiptDto ToReceiptDto(this ProfileOperation operation) =>
        new(
            operation.OperationId,
            operation.Outcome,
            operation.OutcomeCode,
            operation.TargetKind,
            operation.TargetId,
            operation.ResultingRevision,
            operation.RecordedAt
        );
}
