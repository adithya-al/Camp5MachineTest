using StudentManagementSystem2025.Models;

namespace StudentManagementSystem2025.Services
{
    public interface IStudentService
    {
        Student GetStudentRecordByRollNumber(int rollNumber);
        Student GetStudentRecordByUserId(int userId);
    }
}