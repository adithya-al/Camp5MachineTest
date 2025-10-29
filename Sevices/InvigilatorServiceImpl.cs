using StudentManagementSystem2025.Models;
using StudentManagementSystem2025.Repository;
using System.Collections.Generic;

namespace StudentManagementSystem2025.Services
{
    public class InvigilatorServiceImpl : IInvigilatorService
    {
        private readonly IInvigilatorRepository _invigilatorRepository;

        public InvigilatorServiceImpl(IInvigilatorRepository invigilatorRepository)
        {
            _invigilatorRepository = invigilatorRepository;
        }

        public bool AddStudentRecord(Student student)
        {
            return _invigilatorRepository.AddStudent(student);
        }

        public bool UpdateStudentMarks(Student student)
        {
            return _invigilatorRepository.UpdateStudentMarks(student);
        }

        public bool DeleteStudent(int studentId)
        {
            return _invigilatorRepository.DeleteStudent(studentId);
        }

        public IEnumerable<Student> GetAllStudentRecords()
        {
            return _invigilatorRepository.GetAllStudents();
        }

        public Student GetStudentByRollNumber(int rollNumber)
        {
            return _invigilatorRepository.GetStudentByRollNumber(rollNumber);
        }
    }
}