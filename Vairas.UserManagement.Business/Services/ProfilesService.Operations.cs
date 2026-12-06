using System.Text.Json;
using System.Text.Json.Serialization;
using Vairas.UserManagement.Business.Models;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Business.Services;

/// <summary>What each profile command changes once it is admitted and its locks are held.</summary>
public sealed partial class ProfilesService
{
    private const string UserTarget = "UserProfile";

    private Task<CommandOutcome> ApplyCreateUser(ProfileCommandContext context, CancellationToken ct)
    {
        if (context.User is not null)
        {
            return Task.FromResult(Rejected(context, "PROFILE_EXISTS"));
        }

        var command = context.Command;
        store.Add(
            new UserProfile
            {
                UserId = context.UserId,
                IdentityId = context.Actor.IdentityId,
                FirstName = command.FirstName!,
                LastName = command.LastName!,
                EmailAddress = command.EmailAddress,
                PhoneNumber = command.PhoneNumber,
                CreatedAt = context.Now,
                UpdatedAt = context.Now,
            }
        );
        return Task.FromResult(Applied(context, resultingRevision: 1));
    }

    private Task<CommandOutcome> ApplyUpdateUser(ProfileCommandContext context, CancellationToken ct)
    {
        var command = context.Command;
        var user = context.User!;
        user.FirstName = command.FirstName!;
        user.LastName = command.LastName!;
        user.EmailAddress = command.EmailAddress;
        user.PhoneNumber = command.PhoneNumber;
        user.UpdatedAt = context.Now;
        user.Revision++;
        store.Update(user);
        return Task.FromResult(Applied(context, user.Revision));
    }

    private Task<CommandOutcome> ApplyDeactivateUser(ProfileCommandContext context, CancellationToken ct)
    {
        var user = context.User!;
        if (user.Status != UserStatus.Active)
        {
            return Task.FromResult(Applied(context, user.Revision, "ALREADY_INACTIVE"));
        }

        user.Status = UserStatus.Inactive;
        user.Revision++;
        user.UpdatedAt = context.Now;
        store.Update(user);
        AddUserDeactivatedEvent(context, user.Revision);
        return Task.FromResult(Applied(context, user.Revision));
    }

    /// <summary>Creates the student, teacher or administrator profile of a user, or reuses the one that exists.</summary>
    private async Task<CommandOutcome> ApplyRoleProfileAsync(ProfileCommandContext context, CancellationToken ct)
    {
        if (context.User!.Status != UserStatus.Active)
        {
            return Rejected(context, "USER_INACTIVE");
        }

        var kind = context.Command.Kind switch
        {
            ProfileCommandKind.CreateStudent => ProfileKind.Student,
            ProfileCommandKind.CreateTeacher => ProfileKind.Teacher,
            _ => ProfileKind.Administrator,
        };
        var targetKind = $"{kind}Profile";
        var existingId = await store.FindRoleIdAsync(kind, context.UserId, ct);
        if (existingId.HasValue)
        {
            return new(OperationOutcome.Applied, "ALREADY_EXISTS", targetKind, existingId.Value, null);
        }

        await EnsureIssuerActiveAsync(context.Authority, ct);
        var profileId = Guid.NewGuid();
        store.AddRole(kind, profileId, context.UserId, context.Now);
        return new(OperationOutcome.Applied, "APPLIED", targetKind, profileId, null);
    }

    /// <summary>
    /// School validates its local invitation basis before the transaction. User Management owns the issuer's
    /// primary activity and serializes it with deactivation using the same user lock before first creation.
    /// </summary>
    private async Task EnsureIssuerActiveAsync(CommandAuthority authority, CancellationToken ct)
    {
        if (authority.School is null)
        {
            return;
        }

        var issuer =
            authority.School.IssuerUserId is Guid issuerId && issuerId != Guid.Empty
                ? await store.FindUserAsync(issuerId, ct)
                : null;
        if (issuer is null)
        {
            throw ServiceErrors.Forbidden();
        }

        EnsureActive(issuer);
    }

    private static CommandOutcome Applied(
        ProfileCommandContext context,
        long? resultingRevision,
        string code = "APPLIED"
    ) => new(OperationOutcome.Applied, code, UserTarget, context.UserId, resultingRevision);

    private static CommandOutcome Rejected(ProfileCommandContext context, string code) =>
        new(OperationOutcome.Rejected, code, UserTarget, context.UserId, null);

    private void AddUserDeactivatedEvent(ProfileCommandContext context, long revision)
    {
        var actor = context.Actor;
        var eventId = Guid.NewGuid();
        var body = JsonSerializer.Serialize(
            new
            {
                headers = new
                {
                    eventId,
                    eventType = "UserDeactivated",
                    eventVersion = 1,
                    occurredAt = context.Now,
                    producer = "user",
                    correlationId = actor.CorrelationId,
                    causationId = context.Command.OperationId.ToString(),
                    aggregateId = context.UserId,
                    aggregateVersion = revision,
                    traceparent = actor.TraceParent,
                },
                payload = new { userId = context.UserId, deactivatedAt = context.Now },
            },
            new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull }
        );
        store.Add(
            new OutboxMessage
            {
                EventId = eventId,
                AggregateId = context.UserId,
                AggregateVersion = revision,
                EventType = "UserDeactivated",
                Body = body,
                CorrelationId = actor.CorrelationId,
                TraceParent = actor.TraceParent,
                OccurredAt = context.Now,
                NextAttemptAt = context.Now,
            }
        );
    }
}
