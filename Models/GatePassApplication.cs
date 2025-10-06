using System.ComponentModel.DataAnnotations;

namespace MyMvcApp.Models
{
    public class GatePassApplication
    {
        [Required(ErrorMessage = "Last name is required")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Last name can only contain letters and spaces")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "First name is required")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "First name can only contain letters and spaces")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "School year is required")]
        [RegularExpression(@"^\d{4}-\d{4}$", ErrorMessage = "School year must be in format YYYY-YYYY (e.g., 2024-2025)")]
        [Display(Name = "Application for School Year")]
        public string SchoolYear { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date is required")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Date { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Address is required")]
        [MinLength(10, ErrorMessage = "Address must be at least 10 characters")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required")]
        public string Department { get; set; } = string.Empty;

        [Required(ErrorMessage = "Course and year is required")]
        [Display(Name = "Course & Year")]
        public string CourseYear { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vehicle plate number is required")]
        [Display(Name = "Vehicle Plate Number")]
        public string PlateNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Registration expiry date is required")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Registration Expiry Date")]
        public DateTime RegExpiry { get; set; } = DateTime.Today.AddYears(1);

        [Required(ErrorMessage = "Vehicle type is required")]
        [Display(Name = "Vehicle Type")]
        public string VehicleType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Maker/Brand is required")]
        [Display(Name = "Maker/Brand")]
        public string Maker { get; set; } = string.Empty;

        [Required(ErrorMessage = "Color is required")]
        public string Color { get; set; } = string.Empty;
    }
}
