using StudentManagementSystem2025.Models;
using StudentManagementSystem2025.Repository;
using System;

namespace StudentManagementSystem2025.Services
{
    public class StudentServiceImpl : IStudentService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentServiceImpl(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public Student GetStudentRecordByRollNumber(int rollNumber)
        {
            if (rollNumber < 10000 || rollNumber > 99999)
                throw new ArgumentException("Roll number must be a 5-digit number.");

            // You might want to create a specific method for this in repository
            var students = _studentRepository.GetAllStudents();
            foreach (var student in students)
            {
                if (student.RollNumber == rollNumber)
                    return student;
            }
            return null;
        }

        public Student GetStudentRecordByUserId(int userId)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid User ID.");

            return _studentRepository.GetStudentByUserId(userId);
        }
    }
}