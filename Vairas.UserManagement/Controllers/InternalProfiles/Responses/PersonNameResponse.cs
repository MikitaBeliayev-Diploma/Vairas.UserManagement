namespace Vairas.UserManagement.Controllers.InternalProfiles.Responses;

/// <summary>Display name of a user with the role identifiers other services refer to. No contacts or credentials.</summary>
public sealed record PersonNameResponse(
    Guid UserId,
    string FirstName,
    string LastName,
    Guid? StudentId,
    Guid? TeacherId
);
