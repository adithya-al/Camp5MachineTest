using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using StudentManagementSystem2025.Models;
using StudentManagementSystem2025.Services;

namespace StudentManagementSystem2025.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IUserService _userService;
        private readonly IInvigilatorService _invigilatorService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(IUserService userService, IInvigilatorService invigilatorService, ILogger<AdminController> logger)
        {
            _userService = userService;
            _invigilatorService = invigilatorService;
            _logger = logger;
        }

        // GET: /Admin/Dashboard
        public IActionResult Dashboard()
        {
            try
            {
                var students = _invigilatorService.GetAllStudentRecords();
                ViewBag.TotalStudents = students.Count();
                ViewBag.TotalInvigilators = 2; // You can get this from database
                ViewBag.TotalAdmins = 1;
                ViewBag.TotalUsers = ViewBag.TotalStudents + ViewBag.TotalInvigilators + ViewBag.TotalAdmins;

                return View(students);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading admin dashboard");
                TempData["ErrorMessage"] = "An error occurred while loading the dashboard.";
                return View(Enumerable.Empty<Student>());
            }
        }

        // GET: /Admin/SystemOverview
        public IActionResult SystemOverview()
        {
            try
            {
                // This would typically get data from multiple services
                var students = _invigilatorService.GetAllStudentRecords();

                var model = new AdminDashboardViewModel
                {
                    TotalStudents = students.Count(),
                    TotalInvigilators = 2,
                    TotalAdmins = 1,
                    AverageMarks = students.Any() ?
                        students.Average(s => (s.Maths + s.Physics + s.Chemistry + s.English + s.Programming) / 5.0) : 0,
                    TopPerformer = students.OrderByDescending(s =>
                        s.Maths + s.Physics + s.Chemistry + s.English + s.Programming).FirstOrDefault(),
                    SystemUptime = 99.8,
                    RecentActivities = 15,
                    PendingTasks = 3,
                    SystemStatus = "Optimal"
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading system overview");
                TempData["ErrorMessage"] = "An error occurred while loading system overview.";
                return View(new AdminDashboardViewModel());
            }
        }

        // GET: /Admin/UserManagement
        public IActionResult UserManagement()
        {
            // In a real application, you would get users from service
            // For now, return view with sample data or implement proper service
            return View();
        }

        // GET: /Admin/Reports
        public IActionResult Reports()
        {
            try
            {
                var students = _invigilatorService.GetAllStudentRecords();
                var model = new AdminDashboardViewModel
                {
                    TotalStudents = students.Count(),
                    TotalInvigilators = 2,
                    TotalAdmins = 1,
                    AverageMarks = students.Any() ?
                        students.Average(s => (s.Maths + s.Physics + s.Chemistry + s.English + s.Programming) / 5.0) : 0
                };
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading reports");
                TempData["ErrorMessage"] = "An error occurred while loading reports.";
                return View(new AdminDashboardViewModel());
            }
        }
    }
}