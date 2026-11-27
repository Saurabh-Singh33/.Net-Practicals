-- =======================================================================
-- Database: SmartCampusDB
-- Project: Practical 11 - Smart Campus Service Portal (MVC + Database + API)
-- Description: Complete schema DDL, relational constraints, and seed data
-- Compatible with: Microsoft SQL Server / Azure SQL / SQLite
-- =======================================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'SmartCampusDB')
BEGIN
    CREATE DATABASE SmartCampusDB;
END
GO

USE SmartCampusDB;
GO

-- 1. Table: CampusServices (Catalog of services offered across campus)
IF OBJECT_ID(N'dbo.CampusServices', N'U') IS NOT NULL
    DROP TABLE dbo.CampusServices;
GO

CREATE TABLE CampusServices
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Category NVARCHAR(50) NOT NULL,
    Description NVARCHAR(500) NOT NULL,
    IconClass NVARCHAR(50) NOT NULL DEFAULT 'bi-gear',
    EstimatedSlaHours INT NOT NULL DEFAULT 24,
    DepartmentEmail NVARCHAR(120) NOT NULL,
    LeadOfficer NVARCHAR(100) NULL,
    IsActive BIT NOT NULL DEFAULT 1
);
GO

-- 2. Table: Facilities (Smart campus halls, labs, and discussion pods)
IF OBJECT_ID(N'dbo.Facilities', N'U') IS NOT NULL
    DROP TABLE dbo.Facilities;
GO

CREATE TABLE Facilities
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Building NVARCHAR(100) NOT NULL,
    Floor NVARCHAR(50) NOT NULL,
    Capacity INT NOT NULL DEFAULT 30,
    EquipmentSummary NVARCHAR(500) NOT NULL,
    IsAvailable BIT NOT NULL DEFAULT 1,
    ImageUrl NVARCHAR(300) NOT NULL DEFAULT '/images/facility-default.jpg'
);
GO

-- 3. Table: ServiceRequests (Tickets raised by students/faculty)
IF OBJECT_ID(N'dbo.ServiceRequests', N'U') IS NOT NULL
    DROP TABLE dbo.ServiceRequests;
GO

CREATE TABLE ServiceRequests
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    TicketCode NVARCHAR(30) NOT NULL UNIQUE,
    Title NVARCHAR(150) NOT NULL,
    Description NVARCHAR(1500) NOT NULL,
    CampusServiceId INT NOT NULL,
    RequesterName NVARCHAR(100) NOT NULL,
    RequesterRole INT NOT NULL DEFAULT 1, -- 1=Student, 2=Faculty, 3=Staff, 4=Visitor
    RequesterId NVARCHAR(30) NOT NULL,
    RequesterEmail NVARCHAR(120) NOT NULL,
    RequesterPhone NVARCHAR(20) NOT NULL,
    CampusBuilding NVARCHAR(100) NOT NULL,
    RoomOrArea NVARCHAR(100) NOT NULL,
    Priority INT NOT NULL DEFAULT 2,       -- 1=Low, 2=Medium, 3=High, 4=Critical
    Status INT NOT NULL DEFAULT 1,         -- 1=Submitted, 2=Assigned, 3=InProgress, 4=Resolved, 5=Closed, 6=Rejected
    AssignedTechnician NVARCHAR(100) NULL,
    TechnicianNotes NVARCHAR(1000) NULL,
    ResolutionSummary NVARCHAR(1000) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NULL,
    ResolvedAt DATETIME2 NULL,
    StudentRating INT NULL,
    StudentFeedback NVARCHAR(500) NULL,
    CONSTRAINT FK_ServiceRequests_CampusServices FOREIGN KEY (CampusServiceId)
        REFERENCES CampusServices (Id) ON DELETE NO ACTION
);
GO

-- 4. Table: FacilityBookings (Reservations of smart rooms/auditoriums)
IF OBJECT_ID(N'dbo.FacilityBookings', N'U') IS NOT NULL
    DROP TABLE dbo.FacilityBookings;
GO

CREATE TABLE FacilityBookings
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    BookingCode NVARCHAR(30) NOT NULL UNIQUE,
    FacilityId INT NOT NULL,
    BookedBy NVARCHAR(100) NOT NULL,
    UserDepartment NVARCHAR(100) NOT NULL,
    UserEmail NVARCHAR(120) NOT NULL,
    Purpose NVARCHAR(300) NOT NULL,
    StartTime DATETIME2 NOT NULL,
    EndTime DATETIME2 NOT NULL,
    AttendeesCount INT NOT NULL DEFAULT 10,
    Status INT NOT NULL DEFAULT 2, -- 1=PendingApproval, 2=Confirmed, 3=Cancelled, 4=Completed
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_FacilityBookings_Facilities FOREIGN KEY (FacilityId)
        REFERENCES Facilities (Id) ON DELETE CASCADE
);
GO

-- =======================================================================
-- SEED DATA INSERTION
-- =======================================================================

SET IDENTITY_INSERT CampusServices ON;
INSERT INTO CampusServices (Id, Name, Category, Description, IconClass, EstimatedSlaHours, DepartmentEmail, LeadOfficer, IsActive)
VALUES
(1, N'Campus Wi-Fi & IT Infrastructure', N'IT Services', N'High-speed campus network, eduroam access, server connectivity, and IP address allocation.', N'bi-wifi', 12, N'it-helpdesk@campus.edu', N'Er. Vikram Sharma', 1),
(2, N'Smart Classrooms & AV Systems', N'Academics', N'Smart interactive touch panels, 4K laser projectors, audio amplification, and podium mics.', N'bi-display', 6, N'av-support@campus.edu', N'Ms. Priya Nair', 1),
(3, N'Hostel Electrical & Maintenance', N'Hostel', N'Room lighting, power socket repair, hot water geysers, fans, and circuit breaker servicing.', N'bi-lightning-charge', 24, N'hostel-maintenance@campus.edu', N'Mr. Ramesh Patil', 1),
(4, N'Robotics & Computing Lab Services', N'Facilities', N'GPU workstations, oscilloscope calibration, 3D printers, and lab inventory maintenance.', N'bi-cpu', 18, N'labs@campus.edu', N'Dr. Ananya Deshmukh', 1),
(5, N'Campus Security & RFID Access Cards', N'Security', N'Biometric access gates, digital campus ID cards, lost & found, and CCTV camera verification.', N'bi-shield-check', 24, N'security@campus.edu', N'Capt. Sunil Verma', 1),
(6, N'Central Library & Digital Archives', N'Library', N'IEEE/ACM digital library tokens, RFID return kiosks, study pod reservations, and print services.', N'bi-book', 8, N'library@campus.edu', N'Mrs. Sunita Joshi', 1);
SET IDENTITY_INSERT CampusServices OFF;
GO

SET IDENTITY_INSERT Facilities ON;
INSERT INTO Facilities (Id, Name, Building, Floor, Capacity, EquipmentSummary, IsAvailable, ImageUrl)
VALUES
(1, N'Dr. APJ Abdul Kalam Innovation Hub', N'Aryabhatta Block A', N'2nd Floor - Wing B', 60, N'IoT Sensor testbeds, High-Performance AI Rigs, Dual 85" 4K interactive boards, Gigabit Ethernet', 1, N'https://images.unsplash.com/photo-1517245386807-bb43f82c33c4?auto=format&fit=crop&w=800&q=80'),
(2, N'Executive Smart Seminar Hall 1', N'Main Administrative Block', N'Ground Floor', 150, N'JBL Surround acoustics, Christie 4K laser projector, Polycom hybrid conferencing, wireless microphones', 1, N'https://images.unsplash.com/photo-1492684223066-81342ee5ff30?auto=format&fit=crop&w=800&q=80'),
(3, N'Cloud Computing & Cyber Defense Lab', N'Turing Tech Pavilion', N'3rd Floor', 45, N'45 Dell Precision Core-i9 workstations, Cisco Catalyst managed switches, Smart UPS backup', 1, N'https://images.unsplash.com/photo-1526374965328-7f61d4dc18c5?auto=format&fit=crop&w=800&q=80'),
(4, N'Collaborative Brainstorming Pod Alpha', N'Central Learning Library', N'1st Floor Mezzanine', 12, N'Samsung Flip interactive whiteboard, Soundproof acoustic glass, USB-C fast charging stations', 1, N'https://images.unsplash.com/photo-1522071820081-009f0129c71c?auto=format&fit=crop&w=800&q=80');
SET IDENTITY_INSERT Facilities OFF;
GO

SET IDENTITY_INSERT ServiceRequests ON;
INSERT INTO ServiceRequests (Id, TicketCode, Title, Description, CampusServiceId, RequesterName, RequesterRole, RequesterId, RequesterEmail, RequesterPhone, CampusBuilding, RoomOrArea, Priority, Status, AssignedTechnician, TechnicianNotes, ResolutionSummary, CreatedAt, ResolvedAt, StudentRating, StudentFeedback)
VALUES
(1, N'SC-2026-1001', N'Wi-Fi Signal Drop and High Latency in Lab 302', N'Students in CSE practical batch B are experiencing frequent disconnections and authentication timeouts while cloning GitHub repositories.', 1, N'Aarav Kulkarni', 1, N'STU-2024-CSE-042', N'aarav.k@campus.edu', N'+91 98230 11223', N'Aryabhatta Block A', N'Computer Lab 302', 3, 3, N'Naveen Reddy (Network Admin)', N'Access Point AP-AR-302 rebooted and firmware patched. Band steering configured to 5GHz.', NULL, DATEADD(HOUR, -18, SYSUTCDATETIME()), NULL, NULL, NULL),
(2, N'SC-2026-1002', N'Classroom Projector HDMI Port Not Detecting Input', N'The ceiling mount projector in Room 204 fails to recognize HDMI connection from lecturer laptop, displaying ''No Signal'' banner.', 2, N'Prof. Meera Sen', 2, N'FAC-2021-EE-19', N'meera.sen@campus.edu', N'+91 94220 55667', N'Ramanujan Academic Block', N'Lecture Hall 204', 4, 4, N'Suresh Khurana (AV Specialist)', N'Replaced faulty 15m optical HDMI extender cable behind podium wall.', N'Projector HDMI connection tested successfully at 1080p 60Hz. Lecturer confirmed working.', DATEADD(DAY, -2, SYSUTCDATETIME()), DATEADD(HOUR, -20, SYSUTCDATETIME()), 5, N'Resolved within 4 hours before the guest lecture! Excellent service.'),
(3, N'SC-2026-1003', N'Geyser Not Heating in Hostel Block C 2nd Floor Washroom', N'The instant solar-electric water heater has tripped the MCB switch and water remains cold in room corridor 201-208.', 3, N'Rohan Mehta', 1, N'STU-2025-ME-115', N'rohan.m@campus.edu', N'+91 97654 33210', N'Boys Hostel Block C', N'Floor 2 Washroom Wing A', 2, 1, NULL, NULL, NULL, DATEADD(HOUR, -4, SYSUTCDATETIME()), NULL, NULL, NULL),
(4, N'SC-2026-1004', N'RFID Turnstile Gate Not Scanning New Student ID', N'My newly issued Smart Student ID card gets ''Unknown Token'' warning on Gate 2 turnstile while entering campus library.', 5, N'Sneha Patil', 1, N'STU-2026-IT-089', N'sneha.patil@campus.edu', N'+91 91234 56789', N'Main Security Complex', N'Library Entry Gate 2', 1, 2, N'Capt. Sunil Verma', N'Card RFID UID verified. Syncing token with central LDAP database.', NULL, DATEADD(HOUR, -8, SYSUTCDATETIME()), NULL, NULL, NULL);
SET IDENTITY_INSERT ServiceRequests OFF;
GO

SET IDENTITY_INSERT FacilityBookings ON;
INSERT INTO FacilityBookings (Id, BookingCode, FacilityId, BookedBy, UserDepartment, UserEmail, Purpose, StartTime, EndTime, AttendeesCount, Status, CreatedAt)
VALUES
(1, N'BK-2026-501', 1, N'Google Developer Student Club (GDSC)', N'Information Technology', N'gdsc.leads@campus.edu', N'Hands-on .NET Core & Cloud Native Microservices Hackathon Workshop', DATEADD(DAY, 1, SYSUTCDATETIME()), DATEADD(HOUR, 28, SYSUTCDATETIME()), 45, 2, DATEADD(DAY, -1, SYSUTCDATETIME()));
SET IDENTITY_INSERT FacilityBookings OFF;
GO

-- =======================================================================
-- VERIFICATION QUERIES FOR PRACTICAL EVALUATION
-- =======================================================================
SELECT '--- Campus Services Catalog ---' AS TableHeader;
SELECT Id, Name, Category, EstimatedSlaHours, DepartmentEmail, LeadOfficer FROM CampusServices;

SELECT '--- Smart Campus Service Requests ---' AS TableHeader;
SELECT TicketCode, Title, RequesterName, Priority, Status, CreatedAt FROM ServiceRequests;

SELECT '--- Facilities & Smart Rooms ---' AS TableHeader;
SELECT Id, Name, Building, Capacity, IsAvailable FROM Facilities;

SELECT '--- Facility Bookings ---' AS TableHeader;
SELECT BookingCode, FacilityId, BookedBy, Purpose, StartTime, Status FROM FacilityBookings;
GO
