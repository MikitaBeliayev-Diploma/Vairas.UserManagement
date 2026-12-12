namespace Vairas.UserManagement.Business.Constants;

/// <summary>Codes recorded in the operation journal and returned in a receipt.</summary>
public static class OutcomeCodes
{
    public const string Applied = "APPLIED";
    public const string AlreadyExists = "ALREADY_EXISTS";
    public const string AlreadyInactive = "ALREADY_INACTIVE";
    public const string NotFound = "NOT_FOUND";
    public const string ProfileExists = "PROFILE_EXISTS";
    public const string RevisionConflict = "REVISION_CONFLICT";
    public const string UserInactive = "USER_INACTIVE";
}
