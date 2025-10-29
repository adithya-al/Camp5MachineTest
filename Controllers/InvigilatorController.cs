using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using StudentManagementSystem2025.Models;
using StudentManagementSystem2025.Services;

namespace StudentManagementSystem2025.Controllers
{
    [Authorize(Roles = "Invigilator")]
    public class InvigilatorController : Controller
    {
        private readonly IInvigilatorService _invigilatorService;
        private readonly ILogger<InvigilatorController> _logger;

        public InvigilatorController(IInvigilatorService invigilatorService, ILogger<InvigilatorController> logger)
        {
            _invigilatorService = invigilatorService;
            _logger = logger;
        }

        // GET: /Invigilator/Dashboard
        public IActionResult Dashboard()
        {
            try
            {
                var students = _invigilatorService.GetAllStudentRecords();
                ViewBag.TotalStudents = students.Count();
                return View(students);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading dashboard");
                TempData["ErrorMessage"] = "Error loading dashboard";
                return View(Enumerable.Empty<Student>());
            }
        }

        // GET: /Invigilator/AddStudent
        public IActionResult AddStudent()
        {
            return View(new Student());
        }

        // POST: /Invigilator/AddStudent
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddStudent(Student student)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ViewBag.ErrorMessage = "Please fix validation errors";
                    return View(student);
                }

                bool isAdded = _invigilatorService.AddStudentRecord(student);
                if (isAdded)
                {
                    TempData["SuccessMessage"] = $"Student {student.Name} added successfully!";
                    return RedirectToAction("ManageStudents");
                }
                else
                {
                    ViewBag.ErrorMessage = "Failed to add student";
                    return View(student);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding student");
                ViewBag.ErrorMessage = "Error adding student";
                return View(student);
            }
        }

        // GET: /Invigilator/ManageStudents
        public IActionResult ManageStudents()
        {
            try
            {
                var students = _invigilatorService.GetAllStudentRecords();
                return View(students);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading students");
                TempData["ErrorMessage"] = "Error loading students";
                return View(Enumerable.Empty<Student>());
            }
        }

        // GET: /Invigilator/EditStudent/{id}
        public IActionResult EditStudent(int id)
        {
            try
            {
                var students = _invigilatorService.GetAllStudentRecords();
                var student = students.FirstOrDefault(s => s.StudentId == id);

                if (student == null)
                {
                    TempData["ErrorMessage"] = "Student not found";
                    return RedirectToAction("ManageStudents");
                }
                return View(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading student for edit");
                TempData["ErrorMessage"] = "Error loading student";
                return RedirectToAction("ManageStudents");
            }
        }

        // POST: /Invigilator/EditStudent/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditStudent(int id, Student student)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ViewBag.ErrorMessage = "Please fix validation errors";
                    return View(student);
                }

                student.StudentId = id;
                bool isUpdated = _invigilatorService.UpdateStudentMarks(student);

                if (isUpdated)
                {
                    TempData["SuccessMessage"] = $"Student {student.Name} updated successfully!";
                    return RedirectToAction("ManageStudents");
                }
                else
                {
                    ViewBag.ErrorMessage = "Failed to update student";
                    return View(student);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating student");
                ViewBag.ErrorMessage = "Error updating student";
                return View(student);
            }
        }

        // POST: /Invigilator/DeleteStudent/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteStudent(int id)
        {
            try
            {
                bool isDeleted = _invigilatorService.DeleteStudent(id);
                if (isDeleted)
                {
                    TempData["SuccessMessage"] = "Student deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to delete student";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting student");
                TempData["ErrorMessage"] = "Error deleting student";
            }
            return RedirectToAction("ManageStudents");
        }
    }
}