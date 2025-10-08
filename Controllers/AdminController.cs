using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;

namespace MyMvcApp.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            // Simulate admin dashboard data
            var dashboardData = new
            {
                TotalUsers = 245,
                PendingGatePasses = 12,
                PendingReservations = 8,
                PendingLockers = 5,
                TotalApplicationsToday = 15,
                
                RecentGatePassApplications = new[]
                {
                    new { Id = "GP-2025-001", ApplicantName = "John Doe", StudentId = "2021-00123", DateApplied = "Oct 8, 2025", Vehicle = "Honda Civic (ABC-1234)", Status = "Pending", StatusClass = "bg-warning" },
                    new { Id = "GP-2025-002", ApplicantName = "Jane Smith", StudentId = "2021-00456", DateApplied = "Oct 7, 2025", Vehicle = "Toyota Vios (XYZ-5678)", Status = "Pending", StatusClass = "bg-warning" },
                    new { Id = "GP-2025-003", ApplicantName = "Mike Johnson", StudentId = "2021-00789", DateApplied = "Oct 6, 2025", Vehicle = "Yamaha Mio (DEF-9012)", Status = "Approved", StatusClass = "bg-success" },
                    new { Id = "GP-2025-004", ApplicantName = "Sarah Wilson", StudentId = "2021-01012", DateApplied = "Oct 5, 2025", Vehicle = "Suzuki Swift (GHI-3456)", Status = "Rejected", StatusClass = "bg-danger" }
                },
                
                RecentReservationApplications = new[]
                {
                    new { Id = "RES-2025-001", ApplicantName = "Alex Brown", StudentId = "2021-01345", DateApplied = "Oct 8, 2025", Facility = "Conference Room A", Date = "Oct 15, 2025", Status = "Pending", StatusClass = "bg-warning" },
                    new { Id = "RES-2025-002", ApplicantName = "Lisa Garcia", StudentId = "2021-01678", DateApplied = "Oct 7, 2025", Facility = "Gymnasium", Date = "Oct 20, 2025", Status = "Approved", StatusClass = "bg-success" },
                    new { Id = "RES-2025-003", ApplicantName = "David Lee", StudentId = "2021-01901", DateApplied = "Oct 6, 2025", Facility = "Auditorium", Date = "Oct 18, 2025", Status = "Pending", StatusClass = "bg-warning" }
                },
                
                RecentLockerApplications = new[]
                {
                    new { Id = "LOC-2025-001", ApplicantName = "Tom Wilson", StudentId = "2021-02456", DateApplied = "Oct 8, 2025", LockerNumber = "A-123", Status = "Pending", StatusClass = "bg-warning" },
                    new { Id = "LOC-2025-002", ApplicantName = "Amy Davis", StudentId = "2021-02789", DateApplied = "Oct 7, 2025", LockerNumber = "B-045", Status = "Approved", StatusClass = "bg-success" },
                    new { Id = "LOC-2025-003", ApplicantName = "Chris Brown", StudentId = "2021-03012", DateApplied = "Oct 6, 2025", LockerNumber = "C-078", Status = "Pending", StatusClass = "bg-warning" }
                }
            };

            ViewBag.DashboardData = dashboardData;
            return View();
        }

        public IActionResult ManageGatePasses()
        {
            // Simulate all gate pass applications for admin management
            var applications = new[]
            {
                new { Id = "GP-2025-001", ApplicantName = "John Doe", StudentId = "2021-00123", Email = "john.doe@student.uc.edu.ph", DateApplied = "Oct 8, 2025", Vehicle = "Honda Civic (ABC-1234)", Status = "Pending", StatusClass = "bg-warning", UserType = "Student" },
                new { Id = "GP-2025-002", ApplicantName = "Jane Smith", StudentId = "2021-00456", Email = "jane.smith@student.uc.edu.ph", DateApplied = "Oct 7, 2025", Vehicle = "Toyota Vios (XYZ-5678)", Status = "Pending", StatusClass = "bg-warning", UserType = "Student" },
                new { Id = "GP-2025-003", ApplicantName = "Mike Johnson", StudentId = "FAC-001", Email = "mike.johnson@uc.edu.ph", DateApplied = "Oct 6, 2025", Vehicle = "Yamaha Mio (DEF-9012)", Status = "Approved", StatusClass = "bg-success", UserType = "Faculty" },
                new { Id = "GP-2025-004", ApplicantName = "Sarah Wilson", StudentId = "2021-01012", Email = "sarah.wilson@student.uc.edu.ph", DateApplied = "Oct 5, 2025", Vehicle = "Suzuki Swift (GHI-3456)", Status = "Rejected", StatusClass = "bg-danger", UserType = "Student" },
                new { Id = "GP-2025-005", ApplicantName = "Robert Davis", StudentId = "STAFF-001", Email = "robert.davis@uc.edu.ph", DateApplied = "Oct 4, 2025", Vehicle = "Nissan Sentra (JKL-7890)", Status = "Approved", StatusClass = "bg-success", UserType = "Staff" }
            };

            ViewBag.Applications = applications;
            return View();
        }

        public IActionResult ManageReservations()
        {
            // Simulate all reservation applications for admin management
            var applications = new[]
            {
                new { Id = "RES-2025-001", ApplicantName = "Alex Brown", StudentId = "2021-01345", Email = "alex.brown@student.uc.edu.ph", DateApplied = "Oct 8, 2025", Facility = "Conference Room A", Date = "Oct 15, 2025", Time = "9:00 AM - 12:00 PM", Status = "Pending", StatusClass = "bg-warning", UserType = "Student" },
                new { Id = "RES-2025-002", ApplicantName = "Lisa Garcia", StudentId = "2021-01678", Email = "lisa.garcia@student.uc.edu.ph", DateApplied = "Oct 7, 2025", Facility = "Gymnasium", Date = "Oct 20, 2025", Time = "2:00 PM - 6:00 PM", Status = "Approved", StatusClass = "bg-success", UserType = "Student" },
                new { Id = "RES-2025-003", ApplicantName = "David Lee", StudentId = "FAC-002", Email = "david.lee@uc.edu.ph", DateApplied = "Oct 6, 2025", Facility = "Auditorium", Date = "Oct 18, 2025", Time = "10:00 AM - 4:00 PM", Status = "Pending", StatusClass = "bg-warning", UserType = "Faculty" },
                new { Id = "RES-2025-004", ApplicantName = "Emma Thompson", StudentId = "2021-02234", Email = "emma.thompson@student.uc.edu.ph", DateApplied = "Oct 5, 2025", Facility = "Computer Lab 1", Date = "Oct 12, 2025", Time = "1:00 PM - 5:00 PM", Status = "Rejected", StatusClass = "bg-danger", UserType = "Student" }
            };

            ViewBag.Applications = applications;
            return View();
        }

        public IActionResult ManageLockers()
        {
            // Simulate all locker applications for admin management
            var applications = new[]
            {
                new { Id = "LOC-2025-001", ApplicantName = "Tom Wilson", StudentId = "2021-02456", Email = "tom.wilson@student.uc.edu.ph", DateApplied = "Oct 8, 2025", LockerNumber = "A-123", Building = "Main Building", Floor = "1st Floor", Status = "Pending", StatusClass = "bg-warning", UserType = "Student" },
                new { Id = "LOC-2025-002", ApplicantName = "Amy Davis", StudentId = "2021-02789", Email = "amy.davis@student.uc.edu.ph", DateApplied = "Oct 7, 2025", LockerNumber = "B-045", Building = "Science Building", Floor = "2nd Floor", Status = "Approved", StatusClass = "bg-success", UserType = "Student" },
                new { Id = "LOC-2025-003", ApplicantName = "Chris Brown", StudentId = "2021-03012", Email = "chris.brown@student.uc.edu.ph", DateApplied = "Oct 6, 2025", LockerNumber = "C-078", Building = "Engineering Building", Floor = "3rd Floor", Status = "Pending", StatusClass = "bg-warning", UserType = "Student" },
                new { Id = "LOC-2025-004", ApplicantName = "Maria Garcia", StudentId = "2021-03345", Email = "maria.garcia@student.uc.edu.ph", DateApplied = "Oct 5, 2025", LockerNumber = "D-156", Building = "Business Building", Floor = "1st Floor", Status = "Rejected", StatusClass = "bg-danger", UserType = "Student" },
                new { Id = "LOC-2025-005", ApplicantName = "Kevin Lee", StudentId = "FAC-003", Email = "kevin.lee@uc.edu.ph", DateApplied = "Oct 4, 2025", LockerNumber = "F-001", Building = "Faculty Building", Floor = "Ground Floor", Status = "Approved", StatusClass = "bg-success", UserType = "Faculty" }
            };

            ViewBag.Applications = applications;
            return View();
        }

        [HttpPost]
        public IActionResult UpdateApplicationStatus(string applicationId, string status, string type)
        {
            // Simulate updating application status
            // In a real application, this would update the database
            
            return Json(new { success = true, message = $"Application {applicationId} has been {status.ToLower()}." });
        }
    }
}
