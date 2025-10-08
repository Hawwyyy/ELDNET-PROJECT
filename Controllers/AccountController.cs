using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;
using System.Text.Json;

namespace MyMvcApp.Controllers
{
    public class AccountController : Controller
    {
        [HttpPost]
        public IActionResult Login([FromBody] LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Simulate user authentication (in real app, check against database)
                if (model.Email == "student@school.edu" && model.Password == "password123")
                {
                    var user = new User
                    {
                        Id = 1,
                        FirstName = "John",
                        LastName = "Doe",
                        Email = model.Email,
                        StudentId = "2021-00123",
                        UserType = "student"
                    };
                    
                    // In a real app, you would set authentication cookies/JWT here
                    HttpContext.Session.SetString("CurrentUser", JsonSerializer.Serialize(user));
                    
                    return Json(new { success = true, user = new { 
                        name = user.FullName, 
                        email = user.Email, 
                        type = user.UserType,
                        studentId = user.StudentId
                    }});
                }
                else if (model.Email == "faculty@school.edu" && model.Password == "password123")
                {
                    var user = new User
                    {
                        Id = 2,
                        FirstName = "Jane",
                        LastName = "Smith",
                        Email = model.Email,
                        StudentId = "FAC-001",
                        UserType = "faculty"
                    };
                    
                    HttpContext.Session.SetString("CurrentUser", JsonSerializer.Serialize(user));
                    
                    return Json(new { success = true, user = new { 
                        name = user.FullName, 
                        email = user.Email, 
                        type = user.UserType,
                        studentId = user.StudentId
                    }});
                }
                else
                {
                    return Json(new { success = false, message = "Invalid email or password" });
                }
            }
            
            return Json(new { success = false, message = "Please fill in all fields" });
        }
        
        [HttpPost]
        public IActionResult Register([FromBody] RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Simulate user registration (in real app, save to database)
                var user = new User
                {
                    Id = new Random().Next(100, 999),
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    StudentId = model.StudentId,
                    UserType = model.UserType
                };
                
                // In a real app, you would hash the password and save to database
                HttpContext.Session.SetString("CurrentUser", JsonSerializer.Serialize(user));
                
                return Json(new { success = true, user = new { 
                    name = user.FullName, 
                    email = user.Email, 
                    type = user.UserType,
                    studentId = user.StudentId
                }});
            }
            
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            return Json(new { success = false, message = string.Join(", ", errors) });
        }
        
        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("CurrentUser");
            return Json(new { success = true });
        }
        
        [HttpGet]
        public IActionResult GetCurrentUser()
        {
            var userJson = HttpContext.Session.GetString("CurrentUser");
            if (!string.IsNullOrEmpty(userJson))
            {
                var user = JsonSerializer.Deserialize<User>(userJson);
                return Json(new { success = true, user = new { 
                    name = user.FullName, 
                    email = user.Email, 
                    type = user.UserType,
                    studentId = user.StudentId
                }});
            }
            
            return Json(new { success = false });
        }
    }
}
