namespace Vairas.UserManagement.Business.Dtos;

/// <summary>Display name of a user with the role identifiers other services refer to. No contacts or credentials.</summary>
public sealed record PersonNameDto(Guid UserId, string FirstName, string LastName, Guid? StudentId, Guid? TeacherId);
