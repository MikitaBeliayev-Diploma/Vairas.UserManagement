using Vairas.UserManagement.Business.Constants;
using Vairas.UserManagement.Business.Events;
using Vairas.UserManagement.Business.Models;
using Vairas.UserManagement.Domain.Entities;

namespace Vairas.UserManagement.Business.Services;

/// <summary>What each profile command changes once it is admitted and its locks are held.</summary>
public sealed partial class ProfilesService
{
    private Task<CommandOutcome> ApplyCreateUser(ProfileCommandContext context, CancellationToken ct)
    {
        if (context.User is not null)
        {
            return Task.FromResult(Rejected(context, OutcomeCodes.ProfileExists));
        }

        var command = context.Command;
        users.Add(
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
        user.ChangePersonalInformation(
            command.FirstName!,
            command.LastName!,
            command.EmailAddress,
            command.PhoneNumber,
            context.Now
        );
        users.Update(user);
        return Task.FromResult(Applied(context, user.Revision));
    }

    private Task<CommandOutcome> ApplyDeactivateUser(ProfileCommandContext context, CancellationToken ct)
    {
        var user = context.User!;
        if (!user.Deactivate(context.Now))
        {
            return Task.FromResult(Applied(context, user.Revision, OutcomeCodes.AlreadyInactive));
        }

        users.Update(user);
        outbox.Add(UserDeactivatedEventFactory.Create(user, context.Command.OperationId, context.Actor, context.Now));
        return Task.FromResult(Applied(context, user.Revision));
    }

    /// <summary>Creates the student, teacher or administrator profile of a user, or reuses the one that exists.</summary>
    private async Task<CommandOutcome> ApplyRoleProfileAsync(ProfileCommandContext context, CancellationToken ct)
    {
        if (!context.User!.IsActive)
        {
            return Rejected(context, OutcomeCodes.UserInactive);
        }

        var kind = context.Command.Kind switch
        {
            ProfileCommandKind.CreateStudent => ProfileKind.Student,
            ProfileCommandKind.CreateTeacher => ProfileKind.Teacher,
            _ => ProfileKind.Administrator,
        };
        var targetKind = TargetKinds.RoleProfile(kind);
        var existingId = await roles.FindIdAsync(kind, context.UserId, ct);
        if (existingId.HasValue)
        {
            return new(OperationOutcome.Applied, OutcomeCodes.AlreadyExists, targetKind, existingId.Value, null);
        }

        await EnsureIssuerActiveAsync(context.Authority, ct);
        var profileId = Guid.NewGuid();
        roles.Add(kind, profileId, context.UserId, context.Now);
        return new(OperationOutcome.Applied, OutcomeCodes.Applied, targetKind, profileId, null);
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
                ? await users.FindByIdAsync(issuerId, ct)
                : null;
        if (issuer is null)
        {
            throw BusinessErrors.Forbidden();
        }

        EnsureActive(issuer);
    }

    private static CommandOutcome Applied(
        ProfileCommandContext context,
        long? resultingRevision,
        string code = OutcomeCodes.Applied
    ) => new(OperationOutcome.Applied, code, TargetKinds.UserProfile, context.UserId, resultingRevision);

    private static CommandOutcome Rejected(ProfileCommandContext context, string code) =>
        new(OperationOutcome.Rejected, code, TargetKinds.UserProfile, context.UserId, null);
}
