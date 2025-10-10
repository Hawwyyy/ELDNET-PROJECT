using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyMvcApp.Models
{
    [Table("LockerApplications")]
    public class LockerApplication
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Last name can only contain letters and spaces")]
        [Column(TypeName = "nvarchar(50)")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "First name can only contain letters and spaces")]
        [Column(TypeName = "nvarchar(50)")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a category")]
        [StringLength(50)]
        [Column(TypeName = "nvarchar(50)")]
        public string Category { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Department cannot exceed 100 characters")]
        [Column(TypeName = "nvarchar(100)")]
        public string? Department { get; set; }

        [StringLength(50, ErrorMessage = "Course & Year cannot exceed 50 characters")]
        [Column(TypeName = "nvarchar(50)")]
        public string? CourseYear { get; set; }

        [Required(ErrorMessage = "Contact number is required")]
        [Phone(ErrorMessage = "Please enter a valid phone number")]
        [RegularExpression(@"^[0-9+\-\s\(\)]+$", ErrorMessage = "Please enter a valid contact number")]
        [StringLength(20)]
        [Column(TypeName = "nvarchar(20)")]
        public string ContactNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [StringLength(100)]
        [Column(TypeName = "nvarchar(100)")]
        public string EmailAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select locker size")]
        [StringLength(20)]
        [Column(TypeName = "nvarchar(20)")]
        public string LockerSize { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select locker location preference")]
        [StringLength(100)]
        [Column(TypeName = "nvarchar(100)")]
        public string LocationPreference { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please specify rental duration")]
        [Range(1, 12, ErrorMessage = "Rental duration must be between 1 and 12 months")]
        public int RentalDuration { get; set; }

        [Required(ErrorMessage = "Purpose is required")]
        [StringLength(500, ErrorMessage = "Purpose cannot exceed 500 characters")]
        [MinLength(10, ErrorMessage = "Purpose must be at least 10 characters")]
        [Column(TypeName = "nvarchar(500)")]
        public string Purpose { get; set; } = string.Empty;

        [Column(TypeName = "datetime2")]
        public DateTime ApplicationDate { get; set; } = DateTime.Now;

        [StringLength(20)]
        [Column(TypeName = "nvarchar(20)")]
        public string Status { get; set; } = "Pending";
    }
}
