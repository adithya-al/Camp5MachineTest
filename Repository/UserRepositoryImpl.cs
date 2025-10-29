using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using StudentManagementSystem2025.Models;

namespace StudentManagementSystem2025.Repository
{
    public class UserRepositoryImpl : IUserRepository
    {
        private readonly string _connectionString;
        private readonly ILogger<UserRepositoryImpl> _logger;

        public UserRepositoryImpl(IConfiguration configuration, ILogger<UserRepositoryImpl> logger)
        {
            _connectionString = configuration.GetConnectionString("MVCConnectionString");
            _logger = logger;
        }

        public User AuthenticateUser(string username, string password)
        {
            try
            {
                _logger.LogInformation($"Attempting to authenticate user: {username}");

                using (var connection = new SqlConnection(_connectionString))
                {
                    SqlCommand cmd = new SqlCommand("sp_AuthenticateUser", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);

                    connection.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var roleName = reader["RoleName"].ToString();
                            var user = new User
                            {
                                UserId = Convert.ToInt32(reader["UserId"]),
                                Username = reader["Username"].ToString(),
                                RoleId = roleName == "Admin" ? 3 :
                                        roleName == "Invigilator" ? 1 : 2
                            };

                            _logger.LogInformation($"User authenticated successfully: {username}, Role: {roleName}");
                            return user;
                        }
                        else
                        {
                            _logger.LogWarning($"Authentication failed for user: {username}");
                            return null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error authenticating user {username}");
                return null;
            }
        }

        public bool RegisterUser(User user)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    SqlCommand cmd = new SqlCommand("sp_AddUser", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Username", user.Username);
                    cmd.Parameters.AddWithValue("@Password", user.Password);
                    cmd.Parameters.AddWithValue("@RoleId", user.RoleId);

                    connection.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error registering user {user.Username}");
                return false;
            }
        }

        public User GetUserById(int userId)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    string query = "SELECT * FROM Users WHERE UserId = @UserId";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    connection.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                UserId = Convert.ToInt32(reader["UserId"]),
                                Username = reader["Username"].ToString(),
                                RoleId = Convert.ToInt32(reader["RoleId"])
                            };
                        }
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting user by ID {userId}");
                return null;
            }
        }
    }
}