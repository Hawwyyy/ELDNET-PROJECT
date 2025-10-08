using System.ComponentModel.DataAnnotations;

namespace MyMvcApp.Models
{
    public class LockerApplication
    {
        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Last name can only contain letters and spaces")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "First name can only contain letters and spaces")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a category")]
        public string Category { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Department cannot exceed 100 characters")]
        public string? Department { get; set; }

        [StringLength(50, ErrorMessage = "Course & Year cannot exceed 50 characters")]
        public string? CourseYear { get; set; }

        [Required(ErrorMessage = "Contact number is required")]
        [Phone(ErrorMessage = "Please enter a valid phone number")]
        [RegularExpression(@"^[0-9+\-\s\(\)]+$", ErrorMessage = "Please enter a valid contact number")]
        public string ContactNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string EmailAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select locker size")]
        public string LockerSize { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select locker location preference")]
        public string LocationPreference { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please specify rental duration")]
        [Range(1, 12, ErrorMessage = "Rental duration must be between 1 and 12 months")]
        public int RentalDuration { get; set; }

        [Required(ErrorMessage = "Purpose is required")]
        [StringLength(500, ErrorMessage = "Purpose cannot exceed 500 characters")]
        [MinLength(10, ErrorMessage = "Purpose must be at least 10 characters")]
        public string Purpose { get; set; } = string.Empty;

        public DateTime ApplicationDate { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Pending";
    }
}
