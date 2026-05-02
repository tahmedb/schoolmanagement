using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Desktop.Services;

public interface ISessionService
{
    User? CurrentUser { get; }
    bool IsLoggedIn { get; }
    Role CurrentRole { get; }
    void Login(User user);
    void Logout();
}
