namespace Vairas.UserManagement.Business.Models;

/// <summary>What one command changes once it is admitted and its locks are held.</summary>
internal delegate Task<CommandOutcome> ProfileOperationHandler(ProfileCommandContext context, CancellationToken ct);
