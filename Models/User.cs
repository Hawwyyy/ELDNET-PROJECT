using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyMvcApp.Models
{
    [Table("Users")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        
        [Required]
        [StringLength(50)]
        [Column(TypeName = "nvarchar(50)")]
        public string FirstName { get; set; } = "";
        
        [Required]
        [StringLength(50)]
        [Column(TypeName = "nvarchar(50)")]
        public string LastName { get; set; } = "";
        
        [Required]
        [EmailAddress]
        [StringLength(100)]
        [Column(TypeName = "nvarchar(100)")]
        public string Email { get; set; } = "";
        
        [Required]
        [StringLength(20)]
        [Column(TypeName = "nvarchar(20)")]
        public string StudentId { get; set; } = "";
        
        [Required]
        [StringLength(20)]
        [Column(TypeName = "nvarchar(20)")]
        public string UserType { get; set; } = ""; // student, faculty, staff, admin
        
        [Required]
        [StringLength(255)]
        [Column(TypeName = "nvarchar(255)")]
        public string Password { get; set; } = "";
        
        [Column(TypeName = "datetime2")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public bool IsActive { get; set; } = true;
        
        // Display properties - not mapped to database
        [NotMapped]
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
