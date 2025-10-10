using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;
using MyMvcApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MyMvcApp.Controllers
{
    public class GatePassController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<GatePassController> _logger;

        public GatePassController(ApplicationDbContext context, ILogger<GatePassController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            _logger.LogInformation("=== GatePassController.Index called ===");
            // Gate Pass dashboard - no statistics or applications data (admin only)
            return View();
        }

        public IActionResult Apply()
        {
            _logger.LogInformation("=== GatePassController.Apply (GET) called ===");
            var model = new GatePassApplication();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(GatePassApplication model)
        {
            _logger.LogInformation("=== GatePassController.Apply (POST) called ===");
            _logger.LogInformation($"Model data - Name: {model.FirstName} {model.LastName}, Vehicle: {model.PlateNo}");
            
            if (ModelState.IsValid)
            {
                _logger.LogInformation("ModelState is valid, saving to database...");
                
                model.ApplicationDate = DateTime.Now;
                model.Status = "Pending";

                _context.GatePassApplications.Add(model);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation($"Gate pass application saved successfully with ID: {model.Id}");

                TempData["Success"] = "Gate Pass application submitted successfully!";
                return RedirectToAction("Index", "Home");
            }

            _logger.LogWarning("ModelState is invalid:");
            foreach (var modelState in ModelState.Values)
            {
                foreach (var error in modelState.Errors)
                {
                    _logger.LogWarning($"  - {error.ErrorMessage}");
                }
            }

            // If model is not valid, return the view with validation errors
            return View(model);
        }
    }
}
