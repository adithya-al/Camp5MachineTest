using System.Collections.Generic;
using StudentManagementSystem2025.Models;

namespace StudentManagementSystem2025.Repository
{
    public interface IInvigilatorRepository
    {
        bool AddStudent(Student student);
        bool UpdateStudentMarks(Student student);
        bool DeleteStudent(int studentId);
        IEnumerable<Student> GetAllStudents();
        Student GetStudentByRollNumber(int rollNumber);
    }
}