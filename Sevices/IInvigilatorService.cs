using StudentManagementSystem2025.Models;
using System.Collections.Generic;

namespace StudentManagementSystem2025.Services
{
    public interface IInvigilatorService
    {
        bool AddStudentRecord(Student student);
        bool UpdateStudentMarks(Student student);
        bool DeleteStudent(int studentId);
        IEnumerable<Student> GetAllStudentRecords();
        Student GetStudentByRollNumber(int rollNumber);
    }
}