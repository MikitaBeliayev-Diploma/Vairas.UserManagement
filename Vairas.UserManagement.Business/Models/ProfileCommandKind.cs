namespace Vairas.UserManagement.Business.Models;

public enum ProfileCommandKind
{
    CreateUser,
    UpdateUser,
    CreateStudent,
    CreateTeacher,
    CreateAdministrator,
    BootstrapAdministrator,
    Deactivate,
}
