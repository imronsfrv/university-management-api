namespace UniversityManagement.Api.Services.Access.Permissions;

public class CurrentAccess : ICurrentAccess
{
    public UserAccess? User { get; private set; }
    public PermissionAccess? Granted { get; private set; }

    public void SignIn(UserAccess user) => User = user;
    public void Grant(PermissionAccess access) => Granted = access;
}
