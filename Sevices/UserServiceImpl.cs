using StudentManagementSystem2025.Models;
using StudentManagementSystem2025.Repository;
using System;

namespace StudentManagementSystem2025.Services
{
    public class UserServiceImpl : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserServiceImpl(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public User AuthenticateUser(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Username and password are required.");

            return _userRepository.AuthenticateUser(username, password);
        }

        public bool RegisterUser(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Username))
                throw new ArgumentException("Username cannot be empty.");

            return _userRepository.RegisterUser(user);
        }

        public User GetUserById(int userId)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            return _userRepository.GetUserById(userId);
        }
    }
}