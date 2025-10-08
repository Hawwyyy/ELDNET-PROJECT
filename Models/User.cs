using System.ComponentModel.DataAnnotations;

namespace MyMvcApp.Models
{
    public class User
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = "";
        
        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = "";
        
        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = "";
        
        [Required]
        [StringLength(20)]
        public string StudentId { get; set; } = "";
        
        [Required]
        public string UserType { get; set; } = ""; // student, faculty, staff
        
        [Required]
        [MinLength(6)]
        public string Password { get; set; } = "";
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public bool IsActive { get; set; } = true;
        
        // Display properties
        public string FullName => $"{FirstName} {LastName}";
    }
    
    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";
        
        [Required]
        public string Password { get; set; } = "";
        
        public bool RememberMe { get; set; }
    }
    
    public class RegisterViewModel
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = "";
        
        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = "";
        
        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = "";
        
        [Required]
        [StringLength(20)]
        public string StudentId { get; set; } = "";
        
        [Required]
        public string UserType { get; set; } = "";
        
        [Required]
        [MinLength(6)]
        public string Password { get; set; } = "";
        
        [Required]
        [Compare("Password")]
        public string ConfirmPassword { get; set; } = "";
        
        [Required]
        public bool AgreeTerms { get; set; }
    }
}
