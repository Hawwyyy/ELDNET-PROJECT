-- =============================================
-- ELDNET Database Setup Script
-- Database: eldnet
-- Server: eldnet-sql.database.windows.net
-- =============================================

USE [eldnet];
GO

-- =============================================
-- Drop existing tables if they exist (in correct order due to foreign keys)
-- =============================================
IF OBJECT_ID('dbo.ReservationApplications', 'U') IS NOT NULL DROP TABLE dbo.ReservationApplications;
IF OBJECT_ID('dbo.LockerApplications', 'U') IS NOT NULL DROP TABLE dbo.LockerApplications;
IF OBJECT_ID('dbo.GatePassApplications', 'U') IS NOT NULL DROP TABLE dbo.GatePassApplications;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;
GO

-- =============================================
-- Create Users Table
-- =============================================
CREATE TABLE [dbo].[Users] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [FirstName] NVARCHAR(50) NOT NULL,
    [LastName] NVARCHAR(50) NOT NULL,
    [Email] NVARCHAR(100) NOT NULL UNIQUE,
    [StudentId] NVARCHAR(20) NOT NULL UNIQUE,
    [UserType] NVARCHAR(20) NOT NULL, -- student, faculty, staff, admin
    [Password] NVARCHAR(255) NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETDATE(),
    [IsActive] BIT NOT NULL DEFAULT 1
);
GO

-- Create indexes for Users table
CREATE INDEX IX_Users_Email ON [dbo].[Users]([Email]);
CREATE INDEX IX_Users_StudentId ON [dbo].[Users]([StudentId]);
CREATE INDEX IX_Users_UserType ON [dbo].[Users]([UserType]);
GO

-- =============================================
-- Create GatePassApplications Table
-- =============================================
CREATE TABLE [dbo].[GatePassApplications] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [LastName] NVARCHAR(50) NOT NULL,
    [FirstName] NVARCHAR(50) NOT NULL,
    [SchoolYear] NVARCHAR(9) NOT NULL, -- Format: 2024-2025
    [Date] DATE NOT NULL,
    [Address] NVARCHAR(200) NOT NULL,
    [Category] NVARCHAR(50) NOT NULL,
    [Department] NVARCHAR(100) NOT NULL,
    [CourseYear] NVARCHAR(100) NOT NULL,
    [PlateNo] NVARCHAR(20) NOT NULL,
    [RegExpiry] DATE NOT NULL,
    [VehicleType] NVARCHAR(50) NOT NULL,
    [Maker] NVARCHAR(100) NOT NULL,
    [Color] NVARCHAR(50) NOT NULL,
    [Status] NVARCHAR(20) NOT NULL DEFAULT 'Pending', -- Pending, Approved, Rejected
    [ApplicationDate] DATETIME2 NOT NULL DEFAULT GETDATE()
);
GO

-- Create indexes for GatePassApplications table
CREATE INDEX IX_GatePass_Status ON [dbo].[GatePassApplications]([Status]);
CREATE INDEX IX_GatePass_ApplicationDate ON [dbo].[GatePassApplications]([ApplicationDate]);
CREATE INDEX IX_GatePass_PlateNo ON [dbo].[GatePassApplications]([PlateNo]);
GO

-- =============================================
-- Create LockerApplications Table
-- =============================================
CREATE TABLE [dbo].[LockerApplications] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [LastName] NVARCHAR(50) NOT NULL,
    [FirstName] NVARCHAR(50) NOT NULL,
    [Category] NVARCHAR(50) NOT NULL,
    [Department] NVARCHAR(100) NULL,
    [CourseYear] NVARCHAR(50) NULL,
    [ContactNumber] NVARCHAR(20) NOT NULL,
    [EmailAddress] NVARCHAR(100) NOT NULL,
    [LockerSize] NVARCHAR(20) NOT NULL, -- Small, Medium, Large
    [LocationPreference] NVARCHAR(100) NOT NULL,
    [RentalDuration] INT NOT NULL, -- 1-12 months
    [Purpose] NVARCHAR(500) NOT NULL,
    [ApplicationDate] DATETIME2 NOT NULL DEFAULT GETDATE(),
    [Status] NVARCHAR(20) NOT NULL DEFAULT 'Pending' -- Pending, Approved, Rejected
);
GO

-- Create indexes for LockerApplications table
CREATE INDEX IX_Locker_Status ON [dbo].[LockerApplications]([Status]);
CREATE INDEX IX_Locker_ApplicationDate ON [dbo].[LockerApplications]([ApplicationDate]);
CREATE INDEX IX_Locker_Size_Location ON [dbo].[LockerApplications]([LockerSize], [LocationPreference]);
GO

-- =============================================
-- Create ReservationApplications Table
-- =============================================
CREATE TABLE [dbo].[ReservationApplications] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [LastName] NVARCHAR(50) NOT NULL,
    [FirstName] NVARCHAR(50) NOT NULL,
    [Category] NVARCHAR(50) NOT NULL,
    [Department] NVARCHAR(100) NULL,
    [CourseYear] NVARCHAR(50) NULL,
    [FacilityType] NVARCHAR(50) NOT NULL,
    [SpecificFacility] NVARCHAR(100) NOT NULL,
    [ReservationDate] DATE NOT NULL,
    [StartTime] TIME NOT NULL,
    [EndTime] TIME NOT NULL,
    [Purpose] NVARCHAR(500) NOT NULL,
    [NumberOfParticipants] INT NOT NULL,
    [Status] NVARCHAR(20) NOT NULL DEFAULT 'Pending', -- Pending, Approved, Rejected
    [ApplicationDate] DATETIME2 NOT NULL DEFAULT GETDATE()
);
GO

-- Create indexes for ReservationApplications table
CREATE INDEX IX_Reservation_Status ON [dbo].[ReservationApplications]([Status]);
CREATE INDEX IX_Reservation_ApplicationDate ON [dbo].[ReservationApplications]([ApplicationDate]);
CREATE INDEX IX_Reservation_Date ON [dbo].[ReservationApplications]([ReservationDate]);
CREATE INDEX IX_Reservation_Facility ON [dbo].[ReservationApplications]([SpecificFacility]);
GO

-- =============================================
-- Insert Seed Data
-- =============================================

-- Insert Admin User
INSERT INTO [dbo].[Users] ([FirstName], [LastName], [Email], [StudentId], [UserType], [Password], [CreatedAt], [IsActive])
VALUES 
('Admin', 'User', 'admin@eldnet.com', 'ADMIN001', 'admin', 'admin123', GETDATE(), 1);
GO

-- Insert Sample Gate Pass Applications
INSERT INTO [dbo].[GatePassApplications] 
([LastName], [FirstName], [SchoolYear], [Date], [Address], [Category], [Department], [CourseYear], [PlateNo], [RegExpiry], [VehicleType], [Maker], [Color], [Status], [ApplicationDate])
VALUES 
('Doe', 'John', '2024-2025', '2025-10-08', '123 Main Street, Manila City', 'Student', 'College of Engineering', 'BSCS - 3rd Year', 'ABC-1234', '2026-10-08', 'Car', 'Honda Civic', 'Silver', 'Pending', DATEADD(day, -2, GETDATE())),
('Smith', 'Jane', '2024-2025', '2025-10-07', '456 Oak Avenue, Quezon City', 'Student', 'College of Business', 'BSBA - 2nd Year', 'XYZ-5678', '2026-10-07', 'Car', 'Toyota Vios', 'White', 'Approved', DATEADD(day, -3, GETDATE())),
('Johnson', 'Mike', '2024-2025', '2025-10-06', '789 Pine Road, Makati City', 'Faculty', 'College of Arts and Sciences', 'Faculty', 'DEF-9012', '2026-10-06', 'Motorcycle', 'Yamaha Mio', 'Black', 'Rejected', DATEADD(day, -4, GETDATE()));
GO

-- Insert Sample Locker Applications
INSERT INTO [dbo].[LockerApplications] 
([LastName], [FirstName], [Category], [Department], [CourseYear], [ContactNumber], [EmailAddress], [LockerSize], [LocationPreference], [RentalDuration], [Purpose], [Status], [ApplicationDate])
VALUES 
('Garcia', 'Maria', 'Student', 'College of Engineering', 'BSEE - 4th Year', '+63 912 345 6789', 'maria.garcia@student.edu', 'Medium', 'Ground Floor', 6, 'Store textbooks and personal belongings during class hours', 'Pending', DATEADD(day, -1, GETDATE())),
('Rodriguez', 'Carlos', 'Student', 'College of Business', 'MBA - 1st Year', '+63 923 456 7890', 'carlos.rod@student.edu', 'Large', 'Second Floor', 12, 'Store important documents, laptop, and personal items securely', 'Approved', DATEADD(day, -5, GETDATE())),
('Santos', 'Ana', 'Faculty', 'College of Arts and Sciences', 'Faculty', '+63 934 567 8901', 'ana.santos@faculty.edu', 'Small', 'Third Floor', 3, 'Temporary storage for teaching materials and supplies', 'Pending', DATEADD(day, -2, GETDATE()));
GO

-- Insert Sample Reservation Applications
INSERT INTO [dbo].[ReservationApplications] 
([LastName], [FirstName], [Category], [Department], [CourseYear], [FacilityType], [SpecificFacility], [ReservationDate], [StartTime], [EndTime], [Purpose], [NumberOfParticipants], [Status], [ApplicationDate])
VALUES 
('Brown', 'Alex', 'Student', 'College of Engineering', 'BSIT - 3rd Year', 'Conference Room', 'Conference Room A', '2025-10-15', '09:00:00', '12:00:00', 'Group presentation and thesis discussion with panel members', 15, 'Pending', DATEADD(day, -1, GETDATE())),
('Lee', 'Lisa', 'Student Organization', 'College of Business', 'Student Council', 'Gymnasium', 'Main Gymnasium', '2025-10-20', '14:00:00', '18:00:00', 'Annual sports festival and team building activities for students', 200, 'Approved', DATEADD(day, -7, GETDATE())),
('Wilson', 'David', 'Faculty', 'College of Arts and Sciences', 'Faculty', 'Laboratory', 'Computer Laboratory 2', '2025-10-12', '13:00:00', '16:00:00', 'Programming workshop and hands-on training for freshman students', 30, 'Pending', DATEADD(day, -3, GETDATE()));
GO

-- =============================================
-- Verify Data
-- =============================================
PRINT 'Checking table row counts...';
SELECT 'Users' AS TableName, COUNT(*) AS RowCount FROM [dbo].[Users]
UNION ALL
SELECT 'GatePassApplications', COUNT(*) FROM [dbo].[GatePassApplications]
UNION ALL
SELECT 'LockerApplications', COUNT(*) FROM [dbo].[LockerApplications]
UNION ALL
SELECT 'ReservationApplications', COUNT(*) FROM [dbo].[ReservationApplications];
GO

PRINT 'Database setup completed successfully!';
GO
