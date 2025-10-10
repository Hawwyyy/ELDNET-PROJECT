using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;
using MyMvcApp.Data;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MyMvcApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AccountController> _logger;

        public AccountController(ApplicationDbContext context, ILogger<AccountController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginViewModel model)
        {
            _logger.LogInformation("=== AccountController.Login called ===");
            _logger.LogInformation($"Login attempt for email: {model.Email}");
            
            if (ModelState.IsValid)
            {
                _logger.LogInformation("Checking credentials in database...");
                
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == model.Email && u.Password == model.Password && u.IsActive);
                
                if (user != null)
                {
                    _logger.LogInformation($"Login successful for user: {user.FullName} (Type: {user.UserType})");
                    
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
                    _logger.LogWarning($"Login failed - Invalid credentials for email: {model.Email}");
                    return Json(new { success = false, message = "Invalid email or password" });
                }
            }
            
            _logger.LogWarning("Login failed - ModelState invalid");
            return Json(new { success = false, message = "Please fill in all fields" });
        }
        
        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterViewModel model)
        {
            _logger.LogInformation("=== AccountController.Register called ===");
            _logger.LogInformation($"Registration attempt for email: {model.Email}, StudentId: {model.StudentId}");
            
            if (ModelState.IsValid)
            {
                _logger.LogInformation("Checking if user already exists...");
                
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == model.Email || u.StudentId == model.StudentId);
                
                if (existingUser != null)
                {
                    _logger.LogWarning($"Registration failed - User already exists with email: {model.Email} or studentId: {model.StudentId}");
                    return Json(new { success = false, message = "User with this email or student ID already exists" });
                }

                _logger.LogInformation("Creating new user...");
                
                var user = new User
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    StudentId = model.StudentId,
                    UserType = model.UserType,
                    Password = model.Password,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                };
                
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation($"User registered successfully with ID: {user.Id}");
                
                HttpContext.Session.SetString("CurrentUser", JsonSerializer.Serialize(user));
                
                return Json(new { success = true, user = new { 
                    name = user.FullName, 
                    email = user.Email, 
                    type = user.UserType,
                    studentId = user.StudentId
                }});
            }
            
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            _logger.LogWarning($"Registration failed - ModelState invalid: {string.Join(", ", errors)}");
            return Json(new { success = false, message = string.Join(", ", errors) });
        }
        
        [HttpPost]
        public IActionResult Logout()
        {
            _logger.LogInformation("=== AccountController.Logout called ===");
            
            var userJson = HttpContext.Session.GetString("CurrentUser");
            if (!string.IsNullOrEmpty(userJson))
            {
                var user = JsonSerializer.Deserialize<User>(userJson);
                _logger.LogInformation($"User logged out: {user?.Email}");
            }
            
            HttpContext.Session.Remove("CurrentUser");
            return Json(new { success = true });
        }
        
        [HttpGet]
        public IActionResult GetCurrentUser()
        {
            _logger.LogInformation("=== AccountController.GetCurrentUser called ===");
            
            var userJson = HttpContext.Session.GetString("CurrentUser");
            if (!string.IsNullOrEmpty(userJson))
            {
                var user = JsonSerializer.Deserialize<User>(userJson);
                _logger.LogInformation($"Current user found: {user?.Email}");
                
                return Json(new { success = true, user = new { 
                    name = user.FullName, 
                    email = user.Email, 
                    type = user.UserType,
                    studentId = user.StudentId
                }});
            }
            
            _logger.LogInformation("No current user in session");
            return Json(new { success = false });
        }
    }
}
