using StudentManagementSystem2025.Models;

namespace StudentManagementSystem2025.Services
{
    public interface IUserService
    {
        User AuthenticateUser(string username, string password);
        bool RegisterUser(User user);
        User GetUserById(int userId);
    }
}