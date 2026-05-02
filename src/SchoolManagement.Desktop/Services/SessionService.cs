using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Desktop.Services;

public class SessionService : ISessionService
{
    public User? CurrentUser { get; private set; }
    public bool IsLoggedIn => CurrentUser != null;
    public Role CurrentRole => CurrentUser?.Role ?? Role.Student;

    public void Login(User user)
    {
        CurrentUser = user;
    }

    public void Logout()
    {
        CurrentUser = null;
    }
}
