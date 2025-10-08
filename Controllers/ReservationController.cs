using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;

namespace MyMvcApp.Controllers
{
    public class ReservationController : Controller
    {
        public IActionResult Index()
        {
            // Reservation dashboard - no statistics or applications data (admin only)
            return View();
        }

        public IActionResult Apply()
        {
            var model = new ReservationApplication();
            return View(model);
        }

        [HttpPost]
        public JsonResult CheckAvailability(string facilityType, string specificFacility, DateTime reservationDate, string startTime, string endTime)
        {
            // Simulate room availability check
            // In a real application, this would check against a database
            bool isAvailable = SimulateRoomAvailability(facilityType, specificFacility, reservationDate, startTime, endTime);
            
            return Json(new { available = isAvailable });
        }

        private bool SimulateRoomAvailability(string facilityType, string specificFacility, DateTime reservationDate, string startTime, string endTime)
        {
            // Simple simulation logic - you can replace this with actual database logic
            var random = new Random();
            
            // Some rooms are more likely to be available than others
            if (facilityType == "classroom")
            {
                return random.Next(1, 100) > 30; // 70% chance of availability
            }
            else if (facilityType == "laboratory")
            {
                return random.Next(1, 100) > 50; // 50% chance of availability
            }
            else if (facilityType == "auditorium")
            {
                return random.Next(1, 100) > 60; // 40% chance of availability
            }
            else
            {
                return random.Next(1, 100) > 40; // 60% chance of availability
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(ReservationApplication model)
        {
            if (ModelState.IsValid)
            {
                // Process the application
                TempData["Success"] = "Reservation application submitted successfully!";
                return RedirectToAction("Index", "Home");
            }

            // If model is not valid, return the view with validation errors
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Apply(ReservationApplication model)
        {
            if (ModelState.IsValid)
            {
                // Process the application
                TempData["Success"] = "Reservation application submitted successfully!";
                return RedirectToAction("Index", "Reservation");
            }

            // If model is not valid, return the view with validation errors
            return View(model);
        }
    }
}
