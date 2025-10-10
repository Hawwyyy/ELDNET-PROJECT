using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;
using MyMvcApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MyMvcApp.Controllers
{
    public class ReservationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ReservationController> _logger;

        public ReservationController(ApplicationDbContext context, ILogger<ReservationController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            _logger.LogInformation("=== ReservationController.Index called ===");
            return View();
        }

        public IActionResult Apply()
        {
            _logger.LogInformation("=== ReservationController.Apply (GET) called ===");
            var model = new ReservationApplication();
            return View(model);
        }

        [HttpPost]
        public async Task<JsonResult> CheckAvailability(string facilityType, string specificFacility, DateTime reservationDate, string startTime, string endTime)
        {
            _logger.LogInformation($"=== Checking availability - Facility: {specificFacility}, Date: {reservationDate:yyyy-MM-dd}, Time: {startTime}-{endTime} ===");
            
            bool isAvailable = await CheckRoomAvailabilityFromDatabase(facilityType, specificFacility, reservationDate, startTime, endTime);
            
            _logger.LogInformation($"Availability result: {isAvailable}");
            
            return Json(new { available = isAvailable });
        }

        private async Task<bool> CheckRoomAvailabilityFromDatabase(string facilityType, string specificFacility, DateTime reservationDate, string startTime, string endTime)
        {
            if (!TimeSpan.TryParse(startTime, out var start) || !TimeSpan.TryParse(endTime, out var end))
            {
                _logger.LogWarning($"Invalid time format - Start: {startTime}, End: {endTime}");
                return false;
            }

            var hasConflict = await _context.ReservationApplications
                .AnyAsync(r => r.SpecificFacility == specificFacility &&
                              r.ReservationDate.Date == reservationDate.Date &&
                              (r.Status == "Approved" || r.Status == "Pending") &&
                              ((r.StartTime < end && r.EndTime > start)));

            _logger.LogInformation($"Conflict found: {hasConflict}");

            return !hasConflict;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(ReservationApplication model)
        {
            _logger.LogInformation("=== ReservationController.Apply (POST) called ===");
            _logger.LogInformation($"Model data - Name: {model.FirstName} {model.LastName}, Facility: {model.SpecificFacility}, Date: {model.ReservationDate:yyyy-MM-dd}");
            
            if (ModelState.IsValid)
            {
                _logger.LogInformation("ModelState is valid, saving to database...");
                
                model.ApplicationDate = DateTime.Now;
                model.Status = "Pending";

                _context.ReservationApplications.Add(model);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation($"Reservation application saved successfully with ID: {model.Id}");

                TempData["Success"] = "Reservation application submitted successfully!";
                return RedirectToAction("Index", "Reservation");
            }

            _logger.LogWarning("ModelState is invalid:");
            foreach (var modelState in ModelState.Values)
            {
                foreach (var error in modelState.Errors)
                {
                    _logger.LogWarning($"  - {error.ErrorMessage}");
                }
            }

            return View(model);
        }
    }
}
