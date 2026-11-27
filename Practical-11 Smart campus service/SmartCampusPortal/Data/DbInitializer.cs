using Microsoft.EntityFrameworkCore;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.Data;

public static class DbInitializer
{
    public static void Initialize(SmartCampusDbContext context)
    {
        // Ensure database is created
        context.Database.EnsureCreated();

        // Check if data already seeded
        if (context.CampusServices.Any())
        {
            return; // DB already seeded
        }

        // 1. Seed Campus Services Catalog
        var services = new List<CampusService>
        {
            new CampusService
            {
                Name = "Campus Wi-Fi & IT Infrastructure",
                Category = "IT Services",
                Description = "High-speed campus network, eduroam access, server connectivity, and IP address allocation.",
                IconClass = "bi-wifi",
                EstimatedSlaHours = 12,
                DepartmentEmail = "it-helpdesk@campus.edu",
                LeadOfficer = "Er. Vikram Sharma",
                IsActive = true
            },
            new CampusService
            {
                Name = "Smart Classrooms & AV Systems",
                Category = "Academics",
                Description = "Smart interactive touch panels, 4K laser projectors, audio amplification, and podium mics.",
                IconClass = "bi-display",
                EstimatedSlaHours = 6,
                DepartmentEmail = "av-support@campus.edu",
                LeadOfficer = "Ms. Priya Nair",
                IsActive = true
            },
            new CampusService
            {
                Name = "Hostel Electrical & Maintenance",
                Category = "Hostel",
                Description = "Room lighting, power socket repair, hot water geysers, fans, and circuit breaker servicing.",
                IconClass = "bi-lightning-charge",
                EstimatedSlaHours = 24,
                DepartmentEmail = "hostel-maintenance@campus.edu",
                LeadOfficer = "Mr. Ramesh Patil",
                IsActive = true
            },
            new CampusService
            {
                Name = "Robotics & Computing Lab Services",
                Category = "Facilities",
                Description = "GPU workstations, oscilloscope calibration, 3D printers, and lab inventory maintenance.",
                IconClass = "bi-cpu",
                EstimatedSlaHours = 18,
                DepartmentEmail = "labs@campus.edu",
                LeadOfficer = "Dr. Ananya Deshmukh",
                IsActive = true
            },
            new CampusService
            {
                Name = "Campus Security & RFID Access Cards",
                Category = "Security",
                Description = "Biometric access gates, digital campus ID cards, lost & found, and CCTV camera verification.",
                IconClass = "bi-shield-check",
                EstimatedSlaHours = 24,
                DepartmentEmail = "security@campus.edu",
                LeadOfficer = "Capt. Sunil Verma",
                IsActive = true
            },
            new CampusService
            {
                Name = "Central Library & Digital Archives",
                Category = "Library",
                Description = "IEEE/ACM digital library tokens, RFID return kiosks, study pod reservations, and print services.",
                IconClass = "bi-book",
                EstimatedSlaHours = 8,
                DepartmentEmail = "library@campus.edu",
                LeadOfficer = "Mrs. Sunita Joshi",
                IsActive = true
            }
        };

        context.CampusServices.AddRange(services);
        context.SaveChanges();

        // 2. Seed Facilities
        var facilities = new List<Facility>
        {
            new Facility
            {
                Name = "Dr. APJ Abdul Kalam Innovation Hub",
                Building = "Aryabhatta Block A",
                Floor = "2nd Floor - Wing B",
                Capacity = 60,
                EquipmentSummary = "IoT Sensor testbeds, High-Performance AI Rigs, Dual 85\" 4K interactive boards, Gigabit Ethernet",
                IsAvailable = true,
                ImageUrl = "https://images.unsplash.com/photo-1517245386807-bb43f82c33c4?auto=format&fit=crop&w=800&q=80"
            },
            new Facility
            {
                Name = "Executive Smart Seminar Hall 1",
                Building = "Main Administrative Block",
                Floor = "Ground Floor",
                Capacity = 150,
                EquipmentSummary = "JBL Surround acoustics, Christie 4K laser projector, Polycom hybrid conferencing, wireless microphones",
                IsAvailable = true,
                ImageUrl = "https://images.unsplash.com/photo-1492684223066-81342ee5ff30?auto=format&fit=crop&w=800&q=80"
            },
            new Facility
            {
                Name = "Cloud Computing & Cyber Defense Lab",
                Building = "Turing Tech Pavilion",
                Floor = "3rd Floor",
                Capacity = 45,
                EquipmentSummary = "45 Dell Precision Core-i9 workstations, Cisco Catalyst managed switches, Smart UPS backup",
                IsAvailable = true,
                ImageUrl = "https://images.unsplash.com/photo-1526374965328-7f61d4dc18c5?auto=format&fit=crop&w=800&q=80"
            },
            new Facility
            {
                Name = "Collaborative Brainstorming Pod Alpha",
                Building = "Central Learning Library",
                Floor = "1st Floor Mezzanine",
                Capacity = 12,
                EquipmentSummary = "Samsung Flip interactive whiteboard, Soundproof acoustic glass, USB-C fast charging stations",
                IsAvailable = true,
                ImageUrl = "https://images.unsplash.com/photo-1522071820081-009f0129c71c?auto=format&fit=crop&w=800&q=80"
            }
        };

        context.Facilities.AddRange(facilities);
        context.SaveChanges();

        // 3. Seed Realistic Initial Service Requests
        var seededRequests = new List<ServiceRequest>
        {
            new ServiceRequest
            {
                TicketCode = "SC-2026-1001",
                Title = "Wi-Fi Signal Drop and High Latency in Lab 302",
                Description = "Students in CSE practical batch B are experiencing frequent disconnections and authentication timeouts while cloning GitHub repositories.",
                CampusServiceId = services[0].Id,
                RequesterName = "Aarav Kulkarni",
                RequesterRole = RequesterRole.Student,
                RequesterId = "STU-2024-CSE-042",
                RequesterEmail = "aarav.k@campus.edu",
                RequesterPhone = "+91 98230 11223",
                CampusBuilding = "Aryabhatta Block A",
                RoomOrArea = "Computer Lab 302",
                Priority = RequestPriority.High,
                Status = RequestStatus.InProgress,
                AssignedTechnician = "Naveen Reddy (Network Admin)",
                TechnicianNotes = "Access Point AP-AR-302 rebooted and firmware patched. Band steering configured to 5GHz.",
                CreatedAt = DateTime.UtcNow.AddHours(-18)
            },
            new ServiceRequest
            {
                TicketCode = "SC-2026-1002",
                Title = "Classroom Projector HDMI Port Not Detecting Input",
                Description = "The ceiling mount projector in Room 204 fails to recognize HDMI connection from lecturer laptop, displaying 'No Signal' banner.",
                CampusServiceId = services[1].Id,
                RequesterName = "Prof. Meera Sen",
                RequesterRole = RequesterRole.Faculty,
                RequesterId = "FAC-2021-EE-19",
                RequesterEmail = "meera.sen@campus.edu",
                RequesterPhone = "+91 94220 55667",
                CampusBuilding = "Ramanujan Academic Block",
                RoomOrArea = "Lecture Hall 204",
                Priority = RequestPriority.Critical,
                Status = RequestStatus.Resolved,
                AssignedTechnician = "Suresh Khurana (AV Specialist)",
                TechnicianNotes = "Replaced faulty 15m optical HDMI extender cable behind podium wall.",
                ResolutionSummary = "Projector HDMI connection tested successfully at 1080p 60Hz. Lecturer confirmed working.",
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                ResolvedAt = DateTime.UtcNow.AddDays(-1).AddHours(4),
                StudentRating = 5,
                StudentFeedback = "Resolved within 4 hours before the guest lecture! Excellent service."
            },
            new ServiceRequest
            {
                TicketCode = "SC-2026-1003",
                Title = "Geyser Not Heating in Hostel Block C 2nd Floor Washroom",
                Description = "The instant solar-electric water heater has tripped the MCB switch and water remains cold in room corridor 201-208.",
                CampusServiceId = services[2].Id,
                RequesterName = "Rohan Mehta",
                RequesterRole = RequesterRole.Student,
                RequesterId = "STU-2025-ME-115",
                RequesterEmail = "rohan.m@campus.edu",
                RequesterPhone = "+91 97654 33210",
                CampusBuilding = "Boys Hostel Block C",
                RoomOrArea = "Floor 2 Washroom Wing A",
                Priority = RequestPriority.Medium,
                Status = RequestStatus.Submitted,
                CreatedAt = DateTime.UtcNow.AddHours(-4)
            },
            new ServiceRequest
            {
                TicketCode = "SC-2026-1004",
                Title = "RFID Turnstile Gate Not Scanning New Student ID",
                Description = "My newly issued Smart Student ID card gets 'Unknown Token' warning on Gate 2 turnstile while entering campus library.",
                CampusServiceId = services[4].Id,
                RequesterName = "Sneha Patil",
                RequesterRole = RequesterRole.Student,
                RequesterId = "STU-2026-IT-089",
                RequesterEmail = "sneha.patil@campus.edu",
                RequesterPhone = "+91 91234 56789",
                CampusBuilding = "Main Security Complex",
                RoomOrArea = "Library Entry Gate 2",
                Priority = RequestPriority.Low,
                Status = RequestStatus.Assigned,
                AssignedTechnician = "Capt. Sunil Verma",
                TechnicianNotes = "Card RFID UID verified. Syncing token with central LDAP database.",
                CreatedAt = DateTime.UtcNow.AddHours(-8)
            }
        };

        context.ServiceRequests.AddRange(seededRequests);
        context.SaveChanges();

        // 4. Seed Initial Facility Booking
        var booking = new FacilityBooking
        {
            BookingCode = "BK-2026-501",
            FacilityId = facilities[0].Id,
            BookedBy = "Google Developer Student Club (GDSC)",
            UserDepartment = "Information Technology",
            UserEmail = "gdsc.leads@campus.edu",
            Purpose = "Hands-on .NET Core & Cloud Native Microservices Hackathon Workshop",
            StartTime = DateTime.UtcNow.AddDays(1).Date.AddHours(10), // Tomorrow 10 AM
            EndTime = DateTime.UtcNow.AddDays(1).Date.AddHours(14),   // Tomorrow 2 PM
            AttendeesCount = 45,
            Status = BookingStatus.Confirmed,
            CreatedAt = DateTime.UtcNow.AddDays(-1)
        };

        context.FacilityBookings.Add(booking);
        context.SaveChanges();
    }
}
