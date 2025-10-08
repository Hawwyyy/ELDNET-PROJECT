using System.ComponentModel.DataAnnotations;

namespace MyMvcApp.Models
{
    public class ReservationApplication
    {
        [Required(ErrorMessage = "Last name is required")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Last name can only contain letters and spaces")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "First name is required")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "First name can only contain letters and spaces")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required")]
        public string Category { get; set; } = string.Empty;

        [Display(Name = "Department")]
        public string? Department { get; set; }

        [Display(Name = "Course & Year")]
        public string? CourseYear { get; set; }

        [Required(ErrorMessage = "Facility type is required")]
        [Display(Name = "Facility Type")]
        public string FacilityType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Specific facility is required")]
        [Display(Name = "Specific Facility/Room")]
        public string SpecificFacility { get; set; } = string.Empty;

        [Required(ErrorMessage = "Reservation date is required")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Reservation Date")]
        public DateTime ReservationDate { get; set; } = DateTime.Today.AddDays(1);

        [Required(ErrorMessage = "Start time is required")]
        [DataType(DataType.Time)]
        [Display(Name = "Start Time")]
        public TimeSpan StartTime { get; set; }

        [Required(ErrorMessage = "End time is required")]
        [DataType(DataType.Time)]
        [Display(Name = "End Time")]
        public TimeSpan EndTime { get; set; }

        [Required(ErrorMessage = "Purpose is required")]
        [MinLength(10, ErrorMessage = "Purpose must be at least 10 characters")]
        [Display(Name = "Purpose of Reservation")]
        public string Purpose { get; set; } = string.Empty;

        [Required(ErrorMessage = "Number of participants is required")]
        [Range(1, 1000, ErrorMessage = "Number of participants must be between 1 and 1000")]
        [Display(Name = "Number of Participants")]
        public int NumberOfParticipants { get; set; }
    }
}
