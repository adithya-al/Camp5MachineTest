using StudentManagementSystem2025.Models;
using System.Collections.Generic;

namespace StudentManagementSystem2025.Repository
{
    public interface IStudentRepository
    {
        bool AddStudent(Student student);
        Student GetStudentById(int studentId);
        List<Student> GetAllStudents();
        bool UpdateStudent(Student student);
        bool DeleteStudent(int studentId);
        Student AuthenticateStudent(string username, string password);
        Student GetStudentByUserId(int userId); // Add this method
    }
}