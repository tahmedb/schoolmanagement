using SchoolManagement.Domain.Entities.Common;

namespace SchoolManagement.Domain.Services.Interfaces;

public interface IAuthService
{
    Task<User?> LoginAsync(string username, string password);
    Task<User> CreateUserAsync(User user, string password);
    Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
    Task<User?> GetByIdAsync(int userId);
    Task<User> UpdateUserAsync(User user);
}
