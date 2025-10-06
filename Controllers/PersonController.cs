using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;

namespace MyMvcApp.Controllers
{
    public class PersonController : Controller
    {
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Person person)
        {
            if (ModelState.IsValid)
            {
                // Normally you’d save to DB here
                ViewBag.Message = "Person saved successfully!";
                return View("Success", person);
            }
            // If validation fails (like empty FirstName), redisplay form with errors
            return View(person);
        }
    }
}
