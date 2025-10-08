using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;

namespace MyMvcApp.Controllers
{
    public class GatePassController : Controller
    {
        public IActionResult Index()
        {
            // Gate Pass dashboard - no statistics or applications data (admin only)
            return View();
        }

        public IActionResult Apply()
        {
            var model = new GatePassApplication();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Apply(GatePassApplication model)
        {
            if (ModelState.IsValid)
            {
                // Process the application
                TempData["Success"] = "Gate Pass application submitted successfully!";
                return RedirectToAction("Index", "Home");
            }

            // If model is not valid, return the view with validation errors
            return View(model);
        }
    }
}
