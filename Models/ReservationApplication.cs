using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyMvcApp.Models
{
    [Table("ReservationApplications")]
    public class ReservationApplication
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Last name can only contain letters and spaces")]
        [Display(Name = "Last Name")]
        [StringLength(50)]
        [Column(TypeName = "nvarchar(50)")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "First name is required")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "First name can only contain letters and spaces")]
        [Display(Name = "First Name")]
        [StringLength(50)]
        [Column(TypeName = "nvarchar(50)")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required")]
        [StringLength(50)]
        [Column(TypeName = "nvarchar(50)")]
        public string Category { get; set; } = string.Empty;

        [Display(Name = "Department")]
        [StringLength(100)]
        [Column(TypeName = "nvarchar(100)")]
        public string? Department { get; set; }

        [Display(Name = "Course & Year")]
        [StringLength(50)]
        [Column(TypeName = "nvarchar(50)")]
        public string? CourseYear { get; set; }

        [Required(ErrorMessage = "Facility type is required")]
        [Display(Name = "Facility Type")]
        [StringLength(50)]
        [Column(TypeName = "nvarchar(50)")]
        public string FacilityType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Specific facility is required")]
        [Display(Name = "Specific Facility/Room")]
        [StringLength(100)]
        [Column(TypeName = "nvarchar(100)")]
        public string SpecificFacility { get; set; } = string.Empty;

        [Required(ErrorMessage = "Reservation date is required")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Reservation Date")]
        [Column(TypeName = "date")]
        public DateTime ReservationDate { get; set; } = DateTime.Today.AddDays(1);

        [Required(ErrorMessage = "Start time is required")]
        [DataType(DataType.Time)]
        [Display(Name = "Start Time")]
        [Column(TypeName = "time")]
        public TimeSpan StartTime { get; set; }

        [Required(ErrorMessage = "End time is required")]
        [DataType(DataType.Time)]
        [Display(Name = "End Time")]
        [Column(TypeName = "time")]
        public TimeSpan EndTime { get; set; }

        [Required(ErrorMessage = "Purpose is required")]
        [MinLength(10, ErrorMessage = "Purpose must be at least 10 characters")]
        [Display(Name = "Purpose of Reservation")]
        [StringLength(500)]
        [Column(TypeName = "nvarchar(500)")]
        public string Purpose { get; set; } = string.Empty;

        [Required(ErrorMessage = "Number of participants is required")]
        [Range(1, 1000, ErrorMessage = "Number of participants must be between 1 and 1000")]
        public int NumberOfParticipants { get; set; }

        [StringLength(20)]
        [Column(TypeName = "nvarchar(20)")]
        public string Status { get; set; } = "Pending";
        
        [Column(TypeName = "datetime2")]
        public DateTime ApplicationDate { get; set; } = DateTime.Now;
    }
}
