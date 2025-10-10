using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;
using MyMvcApp.Data;
using Microsoft.EntityFrameworkCore;

namespace MyMvcApp.Controllers
{
    public class LockerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<LockerController> _logger;

        public LockerController(ApplicationDbContext context, ILogger<LockerController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            _logger.LogInformation("=== LockerController.Index called ===");
            return View();
        }

        public IActionResult Apply()
        {
            _logger.LogInformation("=== LockerController.Apply (GET) called ===");
            var model = new LockerApplication();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Apply(LockerApplication model)
        {
            _logger.LogInformation("=== LockerController.Apply (POST) called ===");
            _logger.LogInformation($"Model data - Name: {model.FirstName} {model.LastName}, Size: {model.LockerSize}, Location: {model.LocationPreference}");
            
            if (ModelState.IsValid)
            {
                _logger.LogInformation("ModelState is valid, saving to database...");
                
                model.ApplicationDate = DateTime.Now;
                model.Status = "Pending";

                _context.LockerApplications.Add(model);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation($"Locker application saved successfully with ID: {model.Id}");

                TempData["SuccessMessage"] = "Your locker application has been submitted successfully! You will receive a confirmation email shortly.";
                return RedirectToAction("Index");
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

        [HttpPost]
        public async Task<JsonResult> CheckLockerAvailability(string lockerSize, string locationPreference)
        {
            _logger.LogInformation($"=== Checking locker availability - Size: {lockerSize}, Location: {locationPreference} ===");
            
            bool isAvailable = await CheckLockerAvailabilityFromDatabase(lockerSize, locationPreference);
            
            _logger.LogInformation($"Availability result: {isAvailable}");
            
            return Json(new { available = isAvailable });
        }

        private async Task<bool> CheckLockerAvailabilityFromDatabase(string lockerSize, string locationPreference)
        {
            var occupiedCount = await _context.LockerApplications
                .Where(l => l.LockerSize == lockerSize && 
                           l.LocationPreference == locationPreference && 
                           (l.Status == "Approved" || l.Status == "Pending"))
                .CountAsync();
            
            _logger.LogInformation($"Occupied count for {lockerSize}/{locationPreference}: {occupiedCount}");
            
            int maxCapacity = lockerSize switch
            {
                "Small" => 50,
                "Medium" => 30,
                "Large" => 20,
                _ => 30
            };
            
            _logger.LogInformation($"Max capacity: {maxCapacity}");
            
            return occupiedCount < maxCapacity;
        }
    }
}
