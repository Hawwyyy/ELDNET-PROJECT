using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;
using MyMvcApp.Data;
using Microsoft.EntityFrameworkCore;

namespace MyMvcApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AdminController> _logger;

        public AdminController(ApplicationDbContext context, ILogger<AdminController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Dashboard()
        {
            _logger.LogInformation("=== AdminController.Dashboard called ===");
            
            try
            {
                var totalUsers = await _context.Users.CountAsync();
                var pendingGatePasses = await _context.GatePassApplications.CountAsync(g => g.Status == "Pending");
                var pendingReservations = await _context.ReservationApplications.CountAsync(r => r.Status == "Pending");
                var pendingLockers = await _context.LockerApplications.CountAsync(l => l.Status == "Pending");
                var totalApplicationsToday = await _context.GatePassApplications.CountAsync(g => g.ApplicationDate.Date == DateTime.Today)
                                            + await _context.ReservationApplications.CountAsync(r => r.ApplicationDate.Date == DateTime.Today)
                                            + await _context.LockerApplications.CountAsync(l => l.ApplicationDate.Date == DateTime.Today);

                var recentGatePassApplications = await _context.GatePassApplications
                    .OrderByDescending(g => g.ApplicationDate)
                    .Take(4)
                    .Select(g => new
                    {
                        Id = $"GP-{g.Id:D4}",
                        ApplicantName = $"{g.FirstName} {g.LastName}",
                        StudentId = g.Category,
                        DateApplied = g.ApplicationDate.ToString("MMM dd, yyyy"),
                        Vehicle = $"{g.Maker} ({g.PlateNo})",
                        g.Status,
                        StatusClass = g.Status == "Pending" ? "bg-warning" : g.Status == "Approved" ? "bg-success" : "bg-danger"
                    })
                    .ToListAsync();

                var recentReservationApplications = await _context.ReservationApplications
                    .OrderByDescending(r => r.ApplicationDate)
                    .Take(4)
                    .Select(r => new
                    {
                        Id = $"RES-{r.Id:D4}",
                        ApplicantName = $"{r.FirstName} {r.LastName}",
                        StudentId = r.Category,
                        DateApplied = r.ApplicationDate.ToString("MMM dd, yyyy"),
                        Facility = r.SpecificFacility,
                        Date = r.ReservationDate.ToString("MMM dd, yyyy"),
                        r.Status,
                        StatusClass = r.Status == "Pending" ? "bg-warning" : r.Status == "Approved" ? "bg-success" : "bg-danger"
                    })
                    .ToListAsync();

                var recentLockerApplications = await _context.LockerApplications
                    .OrderByDescending(l => l.ApplicationDate)
                    .Take(4)
                    .Select(l => new
                    {
                        Id = $"LOC-{l.Id:D4}",
                        ApplicantName = $"{l.FirstName} {l.LastName}",
                        StudentId = l.Category,
                        DateApplied = l.ApplicationDate.ToString("MMM dd, yyyy"),
                        LockerNumber = $"{l.LockerSize} - {l.LocationPreference}",
                        l.Status,
                        StatusClass = l.Status == "Pending" ? "bg-warning" : l.Status == "Approved" ? "bg-success" : "bg-danger"
                    })
                    .ToListAsync();

                var dashboardData = new
                {
                    TotalUsers = totalUsers,
                    PendingGatePasses = pendingGatePasses,
                    PendingReservations = pendingReservations,
                    PendingLockers = pendingLockers,
                    TotalApplicationsToday = totalApplicationsToday,
                    RecentGatePassApplications = recentGatePassApplications,
                    RecentReservationApplications = recentReservationApplications,
                    RecentLockerApplications = recentLockerApplications
                };

                ViewBag.DashboardData = dashboardData;
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ERROR in AdminController.Dashboard");
                throw;
            }
        }

        public async Task<IActionResult> ManageGatePasses()
        {
            var applications = await _context.GatePassApplications
                .OrderByDescending(g => g.ApplicationDate)
                .Select(g => new
                {
                    Id = $"GP-{g.Id:D4}",
                    ApplicantName = $"{g.FirstName} {g.LastName}",
                    StudentId = g.Category,
                    Email = g.Department,
                    Vehicle = $"{g.Maker} {g.VehicleType} ({g.PlateNo})",
                    DateApplied = g.ApplicationDate.ToString("MMM dd, yyyy"),
                    UserType = g.Category,
                    g.Status,
                    StatusClass = g.Status == "Pending" ? "bg-warning" : g.Status == "Approved" ? "bg-success" : "bg-danger"
                })
                .ToListAsync();
            
            ViewBag.Applications = applications;
            return View();
        }

        public async Task<IActionResult> ManageReservations()
        {
            var applications = await _context.ReservationApplications
                .OrderByDescending(r => r.ApplicationDate)
                .Select(r => new
                {
                    Id = $"RES-{r.Id:D4}",
                    ApplicantName = $"{r.FirstName} {r.LastName}",
                    StudentId = r.Category,
                    Email = r.Department ?? "N/A",
                    Facility = r.SpecificFacility,
                    ReservationDate = r.ReservationDate.ToString("MMM dd, yyyy"),
                    TimeSlot = $"{r.StartTime:hh\\:mm} - {r.EndTime:hh\\:mm}",
                    DateApplied = r.ApplicationDate.ToString("MMM dd, yyyy"),
                    UserType = r.Category,
                    Participants = r.NumberOfParticipants,
                    r.Status,
                    StatusClass = r.Status == "Pending" ? "bg-warning" : r.Status == "Approved" ? "bg-success" : "bg-danger"
                })
                .ToListAsync();
            
            ViewBag.Applications = applications;
            return View();
        }

        public async Task<IActionResult> ManageLockers()
        {
            var applications = await _context.LockerApplications
                .OrderByDescending(l => l.ApplicationDate)
                .Select(l => new
                {
                    Id = $"LOC-{l.Id:D4}",
                    ApplicantName = $"{l.FirstName} {l.LastName}",
                    StudentId = l.Category,
                    Email = l.EmailAddress,
                    LockerDetails = $"{l.LockerSize} - {l.LocationPreference}",
                    Duration = $"{l.RentalDuration} months",
                    DateApplied = l.ApplicationDate.ToString("MMM dd, yyyy"),
                    UserType = l.Category,
                    l.Status,
                    StatusClass = l.Status == "Pending" ? "bg-warning" : l.Status == "Approved" ? "bg-success" : "bg-danger"
                })
                .ToListAsync();
            
            ViewBag.Applications = applications;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateApplicationStatus([FromBody] UpdateStatusRequest request)
        {
            try
            {
                var idString = request.ApplicationId.Split('-').LastOrDefault();
                if (!int.TryParse(idString, out int id))
                {
                    return Json(new { success = false, message = "Invalid application ID" });
                }

                bool updated = false;
                if (request.Type == "GatePass")
                {
                    var app = await _context.GatePassApplications.FindAsync(id);
                    if (app != null) { app.Status = request.Status; updated = true; }
                }
                else if (request.Type == "Reservation")
                {
                    var app = await _context.ReservationApplications.FindAsync(id);
                    if (app != null) { app.Status = request.Status; updated = true; }
                }
                else if (request.Type == "Locker")
                {
                    var app = await _context.LockerApplications.FindAsync(id);
                    if (app != null) { app.Status = request.Status; updated = true; }
                }

                if (updated)
                {
                    await _context.SaveChangesAsync();
                    return Json(new { success = true, message = $"Application {request.Status.ToLower()} successfully" });
                }
                
                return Json(new { success = false, message = "Application not found" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ERROR updating status");
                return Json(new { success = false, message = "Error occurred" });
            }
        }
    }

    public class UpdateStatusRequest
    {
        public string ApplicationId { get; set; } = "";
        public string Status { get; set; } = "";
        public string Type { get; set; } = "";
    }
}
