using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using StudentManagementSystem2025.Models;

namespace StudentManagementSystem2025.Repository
{
    public class StudentRepositoryImpl : IStudentRepository
    {
        private readonly string _connectionString;

        public StudentRepositoryImpl(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MVCConnectionString");
        }

        public bool AddStudent(Student student)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_AddStudent", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", student.UserId ?? (object)System.DBNull.Value);
                cmd.Parameters.AddWithValue("@RollNumber", student.RollNumber);
                cmd.Parameters.AddWithValue("@Name", student.Name);
                cmd.Parameters.AddWithValue("@Maths", student.Maths);
                cmd.Parameters.AddWithValue("@Physics", student.Physics);
                cmd.Parameters.AddWithValue("@Chemistry", student.Chemistry);
                cmd.Parameters.AddWithValue("@English", student.English);
                cmd.Parameters.AddWithValue("@Programming", student.Programming);

                conn.Open();
                int result = cmd.ExecuteNonQuery();
                return result > 0;
            }
        }

        public Student GetStudentById(int studentId)
        {
            Student student = null;
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Students WHERE StudentId = @StudentId AND IsActive = 1";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@StudentId", studentId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    student = new Student
                    {
                        StudentId = Convert.ToInt32(reader["StudentId"]),
                        RollNumber = Convert.ToInt32(reader["RollNumber"]),
                        Name = reader["Name"].ToString(),
                        Maths = Convert.ToInt32(reader["Maths"]),
                        Physics = Convert.ToInt32(reader["Physics"]),
                        Chemistry = Convert.ToInt32(reader["Chemistry"]),
                        English = Convert.ToInt32(reader["English"]),
                        Programming = Convert.ToInt32(reader["Programming"])
                    };
                }
            }
            return student;
        }

        public Student GetStudentByUserId(int userId)
        {
            Student student = null;
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Students WHERE UserId = @UserId AND IsActive = 1";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    student = new Student
                    {
                        StudentId = Convert.ToInt32(reader["StudentId"]),
                        RollNumber = Convert.ToInt32(reader["RollNumber"]),
                        Name = reader["Name"].ToString(),
                        Maths = Convert.ToInt32(reader["Maths"]),
                        Physics = Convert.ToInt32(reader["Physics"]),
                        Chemistry = Convert.ToInt32(reader["Chemistry"]),
                        English = Convert.ToInt32(reader["English"]),
                        Programming = Convert.ToInt32(reader["Programming"])
                    };
                }
            }
            return student;
        }

        public List<Student> GetAllStudents()
        {
            List<Student> students = new List<Student>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllStudents", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    students.Add(new Student
                    {
                        StudentId = Convert.ToInt32(reader["StudentId"]),
                        RollNumber = Convert.ToInt32(reader["RollNumber"]),
                        Name = reader["Name"].ToString(),
                        Maths = Convert.ToInt32(reader["Maths"]),
                        Physics = Convert.ToInt32(reader["Physics"]),
                        Chemistry = Convert.ToInt32(reader["Chemistry"]),
                        English = Convert.ToInt32(reader["English"]),
                        Programming = Convert.ToInt32(reader["Programming"])
                    });
                }
            }
            return students;
        }

        public bool UpdateStudent(Student student)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_UpdateStudentMarks", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@StudentId", student.StudentId);
                cmd.Parameters.AddWithValue("@Maths", student.Maths);
                cmd.Parameters.AddWithValue("@Physics", student.Physics);
                cmd.Parameters.AddWithValue("@Chemistry", student.Chemistry);
                cmd.Parameters.AddWithValue("@English", student.English);
                cmd.Parameters.AddWithValue("@Programming", student.Programming);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteStudent(int studentId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_DeleteStudent", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StudentId", studentId);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Student AuthenticateStudent(string username, string password)
        {
            // This should use the User table for authentication
            // Then get student record by UserId
            return null;
        }
    }
}