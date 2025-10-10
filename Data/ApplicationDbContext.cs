using Microsoft.EntityFrameworkCore;
using MyMvcApp.Models;

namespace MyMvcApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<LockerApplication> LockerApplications { get; set; }
        public DbSet<ReservationApplication> ReservationApplications { get; set; }
        public DbSet<GatePassApplication> GatePassApplications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Admin User
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    FirstName = "Admin",
                    LastName = "User",
                    Email = "admin@eldnet.com",
                    StudentId = "ADMIN001",
                    UserType = "admin",
                    Password = "admin123", // In production, this should be hashed
                    CreatedAt = DateTime.Now,
                    IsActive = true
                }
            );

            // Seed Gate Pass Applications
            modelBuilder.Entity<GatePassApplication>().HasData(
                new GatePassApplication
                {
                    Id = 1,
                    LastName = "Doe",
                    FirstName = "John",
                    SchoolYear = "2024-2025",
                    Date = new DateTime(2025, 10, 8),
                    Address = "123 Main Street, Manila City",
                    Category = "Student",
                    Department = "College of Engineering",
                    CourseYear = "BSCS - 3rd Year",
                    PlateNo = "ABC-1234",
                    RegExpiry = new DateTime(2026, 10, 8),
                    VehicleType = "Car",
                    Maker = "Honda Civic",
                    Color = "Silver",
                    Status = "Pending",
                    ApplicationDate = DateTime.Now.AddDays(-2)
                },
                new GatePassApplication
                {
                    Id = 2,
                    LastName = "Smith",
                    FirstName = "Jane",
                    SchoolYear = "2024-2025",
                    Date = new DateTime(2025, 10, 7),
                    Address = "456 Oak Avenue, Quezon City",
                    Category = "Student",
                    Department = "College of Business",
                    CourseYear = "BSBA - 2nd Year",
                    PlateNo = "XYZ-5678",
                    RegExpiry = new DateTime(2026, 10, 7),
                    VehicleType = "Car",
                    Maker = "Toyota Vios",
                    Color = "White",
                    Status = "Approved",
                    ApplicationDate = DateTime.Now.AddDays(-3)
                },
                new GatePassApplication
                {
                    Id = 3,
                    LastName = "Johnson",
                    FirstName = "Mike",
                    SchoolYear = "2024-2025",
                    Date = new DateTime(2025, 10, 6),
                    Address = "789 Pine Road, Makati City",
                    Category = "Faculty",
                    Department = "College of Arts and Sciences",
                    CourseYear = "Faculty",
                    PlateNo = "DEF-9012",
                    RegExpiry = new DateTime(2026, 10, 6),
                    VehicleType = "Motorcycle",
                    Maker = "Yamaha Mio",
                    Color = "Black",
                    Status = "Rejected",
                    ApplicationDate = DateTime.Now.AddDays(-4)
                }
            );

            // Seed Locker Applications
            modelBuilder.Entity<LockerApplication>().HasData(
                new LockerApplication
                {
                    Id = 1,
                    LastName = "Garcia",
                    FirstName = "Maria",
                    Category = "Student",
                    Department = "College of Engineering",
                    CourseYear = "BSEE - 4th Year",
                    ContactNumber = "+63 912 345 6789",
                    EmailAddress = "maria.garcia@student.edu",
                    LockerSize = "Medium",
                    LocationPreference = "Ground Floor",
                    RentalDuration = 6,
                    Purpose = "Store textbooks and personal belongings during class hours",
                    Status = "Pending",
                    ApplicationDate = DateTime.Now.AddDays(-1)
                },
                new LockerApplication
                {
                    Id = 2,
                    LastName = "Rodriguez",
                    FirstName = "Carlos",
                    Category = "Student",
                    Department = "College of Business",
                    CourseYear = "MBA - 1st Year",
                    ContactNumber = "+63 923 456 7890",
                    EmailAddress = "carlos.rod@student.edu",
                    LockerSize = "Large",
                    LocationPreference = "Second Floor",
                    RentalDuration = 12,
                    Purpose = "Store important documents, laptop, and personal items securely",
                    Status = "Approved",
                    ApplicationDate = DateTime.Now.AddDays(-5)
                },
                new LockerApplication
                {
                    Id = 3,
                    LastName = "Santos",
                    FirstName = "Ana",
                    Category = "Faculty",
                    Department = "College of Arts and Sciences",
                    CourseYear = "Faculty",
                    ContactNumber = "+63 934 567 8901",
                    EmailAddress = "ana.santos@faculty.edu",
                    LockerSize = "Small",
                    LocationPreference = "Third Floor",
                    RentalDuration = 3,
                    Purpose = "Temporary storage for teaching materials and supplies",
                    Status = "Pending",
                    ApplicationDate = DateTime.Now.AddDays(-2)
                }
            );

            // Seed Reservation Applications
            modelBuilder.Entity<ReservationApplication>().HasData(
                new ReservationApplication
                {
                    Id = 1,
                    LastName = "Brown",
                    FirstName = "Alex",
                    Category = "Student",
                    Department = "College of Engineering",
                    CourseYear = "BSIT - 3rd Year",
                    FacilityType = "Conference Room",
                    SpecificFacility = "Conference Room A",
                    ReservationDate = new DateTime(2025, 10, 15),
                    StartTime = new TimeSpan(9, 0, 0),
                    EndTime = new TimeSpan(12, 0, 0),
                    Purpose = "Group presentation and thesis discussion with panel members",
                    NumberOfParticipants = 15,
                    Status = "Pending",
                    ApplicationDate = DateTime.Now.AddDays(-1)
                },
                new ReservationApplication
                {
                    Id = 2,
                    LastName = "Lee",
                    FirstName = "Lisa",
                    Category = "Student Organization",
                    Department = "College of Business",
                    CourseYear = "Student Council",
                    FacilityType = "Gymnasium",
                    SpecificFacility = "Main Gymnasium",
                    ReservationDate = new DateTime(2025, 10, 20),
                    StartTime = new TimeSpan(14, 0, 0),
                    EndTime = new TimeSpan(18, 0, 0),
                    Purpose = "Annual sports festival and team building activities for students",
                    NumberOfParticipants = 200,
                    Status = "Approved",
                    ApplicationDate = DateTime.Now.AddDays(-7)
                },
                new ReservationApplication
                {
                    Id = 3,
                    LastName = "Wilson",
                    FirstName = "David",
                    Category = "Faculty",
                    Department = "College of Arts and Sciences",
                    CourseYear = "Faculty",
                    FacilityType = "Laboratory",
                    SpecificFacility = "Computer Laboratory 2",
                    ReservationDate = new DateTime(2025, 10, 12),
                    StartTime = new TimeSpan(13, 0, 0),
                    EndTime = new TimeSpan(16, 0, 0),
                    Purpose = "Programming workshop and hands-on training for freshman students",
                    NumberOfParticipants = 30,
                    Status = "Pending",
                    ApplicationDate = DateTime.Now.AddDays(-3)
                }
            );
        }
    }
}
