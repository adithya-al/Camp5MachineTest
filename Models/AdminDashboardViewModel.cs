namespace StudentManagementSystem2025.Models
{
    public class AdminDashboardViewModel
    {
        public int TotalStudents { get; set; }
        public int TotalInvigilators { get; set; }
        public int TotalAdmins { get; set; }
        public int TotalUsers => TotalStudents + TotalInvigilators + TotalAdmins;
        public double AverageMarks { get; set; }
        public Student? TopPerformer { get; set; }
        public int ActiveStudents { get; set; }
        public int InactiveStudents { get; set; }

        // Additional properties for admin dashboard
        public double SystemUptime { get; set; }
        public int RecentActivities { get; set; }
        public int PendingTasks { get; set; }
        public string SystemStatus { get; set; } = "Operational";
    }
}