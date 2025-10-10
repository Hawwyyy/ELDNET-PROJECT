using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyMvcApp.Models
{
    [Table("GatePassApplications")]
    public class GatePassApplication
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

        [Required(ErrorMessage = "School year is required")]
        [RegularExpression(@"^\d{4}-\d{4}$", ErrorMessage = "School year must be in format YYYY-YYYY (e.g., 2024-2025)")]
        [Display(Name = "Application for School Year")]
        [StringLength(9)]
        [Column(TypeName = "nvarchar(9)")]
        public string SchoolYear { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date is required")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Column(TypeName = "date")]
        public DateTime Date { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Address is required")]
        [MinLength(10, ErrorMessage = "Address must be at least 10 characters")]
        [StringLength(200)]
        [Column(TypeName = "nvarchar(200)")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required")]
        [StringLength(50)]
        [Column(TypeName = "nvarchar(50)")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required")]
        [StringLength(100)]
        [Column(TypeName = "nvarchar(100)")]
        public string Department { get; set; } = string.Empty;

        [Required(ErrorMessage = "Course and year is required")]
        [Display(Name = "Course & Year")]
        [StringLength(100)]
        [Column(TypeName = "nvarchar(100)")]
        public string CourseYear { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vehicle plate number is required")]
        [Display(Name = "Vehicle Plate Number")]
        [StringLength(20)]
        [Column(TypeName = "nvarchar(20)")]
        public string PlateNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Registration expiry date is required")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Registration Expiry Date")]
        [Column(TypeName = "date")]
        public DateTime RegExpiry { get; set; } = DateTime.Today.AddYears(1);

        [Required(ErrorMessage = "Vehicle type is required")]
        [Display(Name = "Vehicle Type")]
        [StringLength(50)]
        [Column(TypeName = "nvarchar(50)")]
        public string VehicleType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Maker/Brand is required")]
        [Display(Name = "Maker/Brand")]
        [StringLength(100)]
        [Column(TypeName = "nvarchar(100)")]
        public string Maker { get; set; } = string.Empty;

        [Required(ErrorMessage = "Color is required")]
        [StringLength(50)]
        [Column(TypeName = "nvarchar(50)")]
        public string Color { get; set; } = string.Empty;

        [StringLength(20)]
        [Column(TypeName = "nvarchar(20)")]
        public string Status { get; set; } = "Pending";
        
        [Column(TypeName = "datetime2")]
        public DateTime ApplicationDate { get; set; } = DateTime.Now;
    }
}
