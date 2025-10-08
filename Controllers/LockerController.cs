using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;

namespace MyMvcApp.Controllers
{
    public class LockerController : Controller
    {
        public IActionResult Index()
        {
            // Locker dashboard - no statistics or applications data (admin only)
            return View();
        }

        public IActionResult Apply()
        {
            var model = new LockerApplication();
            return View(model);
        }

        [HttpPost]
        public IActionResult Apply(LockerApplication model)
        {
            if (ModelState.IsValid)
            {
                // In a real application, save to database
                // For now, just redirect with success message
                TempData["SuccessMessage"] = "Your locker application has been submitted successfully! You will receive a confirmation email shortly.";
                return RedirectToAction("Index");
            }

            return View(model);
        }

        [HttpPost]
        public JsonResult CheckLockerAvailability(string lockerSize, string locationPreference)
        {
            // Simulate locker availability check
            // In a real application, this would check against a database
            bool isAvailable = SimulateLockerAvailability(lockerSize, locationPreference);
            
            return Json(new { available = isAvailable });
        }

        private bool SimulateLockerAvailability(string lockerSize, string locationPreference)
        {
            // Simple simulation logic - you can replace this with actual database logic
            var random = new Random();
            
            // Some locker sizes and locations are more likely to be available than others
            if (lockerSize == "small")
            {
                return random.Next(1, 100) > 20; // 80% chance of availability
            }
            else if (lockerSize == "medium")
            {
                return random.Next(1, 100) > 40; // 60% chance of availability
            }
            else if (lockerSize == "large")
            {
                return random.Next(1, 100) > 60; // 40% chance of availability
            }
            else
            {
                return random.Next(1, 100) > 30; // 70% chance of availability
            }
        }
    }
}
