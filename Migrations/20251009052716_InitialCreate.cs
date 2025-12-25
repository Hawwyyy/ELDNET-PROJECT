using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MyMvcApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GatePassApplications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SchoolYear = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Department = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CourseYear = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PlateNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RegExpiry = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VehicleType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Maker = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Color = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ApplicationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GatePassApplications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LockerApplications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Department = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CourseYear = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ContactNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmailAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LockerSize = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LocationPreference = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RentalDuration = table.Column<int>(type: "int", nullable: false),
                    Purpose = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ApplicationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LockerApplications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReservationApplications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Department = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CourseYear = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FacilityType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SpecificFacility = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReservationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    EndTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    Purpose = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NumberOfParticipants = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ApplicationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReservationApplications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StudentId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    UserType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "GatePassApplications",
                columns: new[] { "Id", "Address", "ApplicationDate", "Category", "Color", "CourseYear", "Date", "Department", "FirstName", "LastName", "Maker", "PlateNo", "RegExpiry", "SchoolYear", "Status", "VehicleType" },
                values: new object[,]
                {
                    { 1, "123 Main Street, Manila City", new DateTime(2025, 10, 7, 13, 27, 14, 566, DateTimeKind.Local).AddTicks(1928), "Student", "Silver", "BSCS - 3rd Year", new DateTime(2025, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "College of Engineering", "John", "Doe", "Honda Civic", "ABC-1234", new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "2024-2025", "Pending", "Car" },
                    { 2, "456 Oak Avenue, Quezon City", new DateTime(2025, 10, 6, 13, 27, 14, 566, DateTimeKind.Local).AddTicks(1938), "Student", "White", "BSBA - 2nd Year", new DateTime(2025, 10, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "College of Business", "Jane", "Smith", "Toyota Vios", "XYZ-5678", new DateTime(2026, 10, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "2024-2025", "Approved", "Car" },
                    { 3, "789 Pine Road, Makati City", new DateTime(2025, 10, 5, 13, 27, 14, 566, DateTimeKind.Local).AddTicks(1942), "Faculty", "Black", "Faculty", new DateTime(2025, 10, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "College of Arts and Sciences", "Mike", "Johnson", "Yamaha Mio", "DEF-9012", new DateTime(2026, 10, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "2024-2025", "Rejected", "Motorcycle" }
                });

            migrationBuilder.InsertData(
                table: "LockerApplications",
                columns: new[] { "Id", "ApplicationDate", "Category", "ContactNumber", "CourseYear", "Department", "EmailAddress", "FirstName", "LastName", "LocationPreference", "LockerSize", "Purpose", "RentalDuration", "Status" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 10, 8, 13, 27, 14, 566, DateTimeKind.Local).AddTicks(1998), "Student", "+63 912 345 6789", "BSEE - 4th Year", "College of Engineering", "maria.garcia@student.edu", "Maria", "Garcia", "Ground Floor", "Medium", "Store textbooks and personal belongings during class hours", 6, "Pending" },
                    { 2, new DateTime(2025, 10, 4, 13, 27, 14, 566, DateTimeKind.Local).AddTicks(2001), "Student", "+63 923 456 7890", "MBA - 1st Year", "College of Business", "carlos.rod@student.edu", "Carlos", "Rodriguez", "Second Floor", "Large", "Store important documents, laptop, and personal items securely", 12, "Approved" },
                    { 3, new DateTime(2025, 10, 7, 13, 27, 14, 566, DateTimeKind.Local).AddTicks(2004), "Faculty", "+63 934 567 8901", "Faculty", "College of Arts and Sciences", "ana.santos@faculty.edu", "Ana", "Santos", "Third Floor", "Small", "Temporary storage for teaching materials and supplies", 3, "Pending" }
                });

            migrationBuilder.InsertData(
                table: "ReservationApplications",
                columns: new[] { "Id", "ApplicationDate", "Category", "CourseYear", "Department", "EndTime", "FacilityType", "FirstName", "LastName", "NumberOfParticipants", "Purpose", "ReservationDate", "SpecificFacility", "StartTime", "Status" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 10, 8, 13, 27, 14, 566, DateTimeKind.Local).AddTicks(2032), "Student", "BSIT - 3rd Year", "College of Engineering", new TimeSpan(0, 12, 0, 0, 0), "Conference Room", "Alex", "Brown", 15, "Group presentation and thesis discussion with panel members", new DateTime(2025, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Conference Room A", new TimeSpan(0, 9, 0, 0, 0), "Pending" },
                    { 2, new DateTime(2025, 10, 2, 13, 27, 14, 566, DateTimeKind.Local).AddTicks(2036), "Student Organization", "Student Council", "College of Business", new TimeSpan(0, 18, 0, 0, 0), "Gymnasium", "Lisa", "Lee", 200, "Annual sports festival and team building activities for students", new DateTime(2025, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Main Gymnasium", new TimeSpan(0, 14, 0, 0, 0), "Approved" },
                    { 3, new DateTime(2025, 10, 6, 13, 27, 14, 566, DateTimeKind.Local).AddTicks(2040), "Faculty", "Faculty", "College of Arts and Sciences", new TimeSpan(0, 16, 0, 0, 0), "Laboratory", "David", "Wilson", 30, "Programming workshop and hands-on training for freshman students", new DateTime(2025, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Computer Laboratory 2", new TimeSpan(0, 13, 0, 0, 0), "Pending" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "FirstName", "IsActive", "LastName", "Password", "StudentId", "UserType" },
                values: new object[] { 1, new DateTime(2025, 10, 9, 13, 27, 14, 566, DateTimeKind.Local).AddTicks(1791), "admin@eldnet.com", "Admin", true, "User", "admin123", "ADMIN001", "admin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GatePassApplications");

            migrationBuilder.DropTable(
                name: "LockerApplications");

            migrationBuilder.DropTable(
                name: "ReservationApplications");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
