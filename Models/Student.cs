using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem2025.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Roll Number is required.")]
        [Range(10000, 99999, ErrorMessage = "Roll Number must be a 5-digit number.")]
        public int RollNumber { get; set; }

        public int? UserId { get; set; }

        [Required(ErrorMessage = "Student Name is required.")]
        [StringLength(30, ErrorMessage = "Student Name cannot exceed 30 characters.")]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Name can only contain letters and spaces.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Maths mark is required.")]
        [Range(1, 100, ErrorMessage = "Maths mark must be between 1 and 100.")]
        public int Maths { get; set; }

        [Required(ErrorMessage = "Physics mark is required.")]
        [Range(1, 100, ErrorMessage = "Physics mark must be between 1 and 100.")]
        public int Physics { get; set; }

        [Required(ErrorMessage = "Chemistry mark is required.")]
        [Range(1, 100, ErrorMessage = "Chemistry mark must be between 1 and 100.")]
        public int Chemistry { get; set; }

        [Required(ErrorMessage = "English mark is required.")]
        [Range(1, 100, ErrorMessage = "English mark must be between 1 and 100.")]
        public int English { get; set; }

        [Required(ErrorMessage = "Programming mark is required.")]
        [Range(1, 100, ErrorMessage = "Programming mark must be between 1 and 100.")]
        public int Programming { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation property - fixed
        public User? User { get; set; }
    }
}