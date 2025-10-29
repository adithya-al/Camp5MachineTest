using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem2025.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(30, ErrorMessage = "Username cannot exceed 30 characters.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, ErrorMessage = "Password cannot exceed 100 characters.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role selection is required.")]
        public int RoleId { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation property
        public Role? Role { get; set; }

        // Helper property to get role name
        public string RoleName => RoleId switch
        {
            1 => "Invigilator",
            2 => "Student",
            3 => "Admin",
            _ => "Unknown"
        };
    }
}