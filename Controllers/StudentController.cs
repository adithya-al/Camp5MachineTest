using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using StudentManagementSystem2025.Models;
using StudentManagementSystem2025.Services;

namespace StudentManagementSystem2025.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly ILogger<StudentController> _logger;

        public StudentController(IStudentService studentService, ILogger<StudentController> logger)
        {
            _studentService = studentService;
            _logger = logger;
        }

        // GET: /Student/Dashboard
        public IActionResult Dashboard()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                var student = _studentService.GetStudentRecordByUserId(userId);

                if (student == null)
                {
                    TempData["ErrorMessage"] = "Student record not found.";
                    return View();
                }

                ViewBag.TotalMarks = student.Maths + student.Physics + student.Chemistry + student.English + student.Programming;
                ViewBag.Percentage = Math.Round(ViewBag.TotalMarks / 5.0, 2);

                return View(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading student dashboard for user {UserId}", User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                TempData["ErrorMessage"] = "An error occurred while loading your dashboard.";
                return View();
            }
        }

        // GET: /Student/MyMarks
        public IActionResult MyMarks()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                var student = _studentService.GetStudentRecordByUserId(userId);

                if (student == null)
                {
                    TempData["ErrorMessage"] = "Student record not found.";
                    return View();
                }

                return View(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading student marks for user {UserId}", User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                TempData["ErrorMessage"] = "An error occurred while loading your marks.";
                return View();
            }
        }

        // GET: /Student/Profile
        public IActionResult Profile()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                var student = _studentService.GetStudentRecordByUserId(userId);

                if (student == null)
                {
                    TempData["ErrorMessage"] = "Student profile not found.";
                    return View();
                }

                return View(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading student profile for user {UserId}", User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                TempData["ErrorMessage"] = "An error occurred while loading your profile.";
                return View();
            }
        }
    }
}