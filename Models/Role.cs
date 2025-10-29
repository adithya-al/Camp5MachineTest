using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem2025.Models
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required(ErrorMessage = "Role Name is required.")]
        [StringLength(30, ErrorMessage = "Role Name cannot exceed 30 characters.")]
        public string RoleName { get; set; } = string.Empty;
    }
}
