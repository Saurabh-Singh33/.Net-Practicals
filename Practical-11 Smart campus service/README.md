# Practical 11: Smart Campus Service Portal – Feature Extension
### (Integrating ASP.NET Core MVC + Entity Framework Core Database + RESTful Web API)

---

## 📌 Project Overview
The **Smart Campus Service Portal** is a production-grade enterprise web application built on **.NET 10**. It showcases an end-to-end integration of the three fundamental pillars of modern software development:
1. **Presentation Layer (MVC)**: Server-side rendered Razor Views styled with **Bootstrap 5**, client-side validation, interactive dashboards, ticket status steppers, and responsive mobile-first UI.
2. **Persistence Layer (Database & EF Core)**: Relational database management using **Entity Framework Core**, automatic SQLite file creation and seeding (`DbInitializer`), alongside a production-ready SQL Server DDL/DML script (`SmartCampusDB.sql`).
3. **Integration Layer (RESTful Web API)**: Decoupled JSON REST API endpoints (`/api/v1/...`) supporting full CRUD operations, live ticket tracking, query filtering, and OpenAPI documentation rendered via **Scalar**.

---

## 🎯 Practical Objectives
1. **Unified Architecture**: Combine ASP.NET Core MVC controllers and API controllers within a single cleanly architected solution.
2. **Relational Data Modeling**: Implement 1-to-many relational mappings between `CampusService` and `ServiceRequest`, and `Facility` and `FacilityBooking`.
3. **Dependency Injection & Clean Separation**: Isolate business logic into scoped services (`ICampusCatalogService`, `IServiceRequestService`, `IFacilityService`).
4. **Interactive Feature Integration**: Enable client-side Razor Views to consume both server-rendered models and real-time Web API endpoints via asynchronous JavaScript (`fetch`/AJAX) without page reloads.
5. **OpenAPI & Automated Verification**: Expose live OpenAPI documentation (`/scalar/v1`) and automate complete validation using a PowerShell test runner (`test-portal.ps1`).

---

## 🏛️ System Architecture

### 3-Tier Integrated Pipeline

```text
  ┌────────────────────────────────────────────────────────────────────────┐
  │                           Client Browser                               │
  │     [ Razor Server-Side UI ]   <─────── AJAX Fetch ───────>   [ REST ] │
  └───────────────────┬────────────────────────────────────────────┬───────┘
                      │ HTTP GET/POST                              │ HTTP JSON
                      ▼                                            ▼
  ┌───────────────────────────────────────┐  ┌─────────────────────────────┐
  │        ASP.NET Core MVC Layer         │  │     RESTful Web API Layer   │
  │    (HomeController, ServiceRequests,  │  │  (/api/v1/servicerequests,  │
  │         FacilitiesController)         │  │   /api/v1/facilities, etc.) │
  └───────────────────┬───────────────────┘  └─────────────┬───────────────┘
                      │                                    │
                      └─────────────────┬──────────────────┘
                                        ▼
                     ┌────────────────────────────────────┐
                     │    Scoped Service Layer (DI)       │
                     │  - CampusCatalogService            │
                     │  - ServiceRequestService           │
                     │  - FacilityService                 │
                     └──────────────────┬─────────────────┘
                                        ▼
                     ┌────────────────────────────────────┐
                     │    EF Core DbContext & Models      │
                     │  (SmartCampusDbContext)            │
                     └──────────────────┬─────────────────┘
                                        ▼
                     ┌────────────────────────────────────┐
                     │ Relational Database (SQLite / SQL) │
                     │  - CampusServices                  │
                     │  - ServiceRequests                 │
                     │  - Facilities                      │
                     │  - FacilityBookings                │
                     └────────────────────────────────────┘
```

---

## 🗄️ Database Design & Relational Schema

### Entity-Relationship (ER) Overview
- **`CampusServices`** (1) ───< **`ServiceRequests`** (Many)
- **`Facilities`** (1) ───< **`FacilityBookings`** (Many)

### Table Structures

#### 1. `CampusServices`
| Column Name | Data Type | Constraints | Description |
|---|---|---|---|
| `Id` | `INT` | PK, Identity | Unique Service Identifier |
| `Name` | `NVARCHAR(100)` | NOT NULL | Service Name (e.g., Campus Wi-Fi & IT) |
| `Category` | `NVARCHAR(50)` | NOT NULL | Academic, IT, Hostel, Facilities, Security |
| `Description` | `NVARCHAR(500)` | NOT NULL | Scope of the service |
| `IconClass` | `NVARCHAR(50)` | NOT NULL | Bootstrap Icon class (e.g., `bi-wifi`) |
| `EstimatedSlaHours`| `INT` | NOT NULL | Target SLA resolution turnaround (hours) |
| `DepartmentEmail` | `NVARCHAR(120)` | NOT NULL | Responsible department email |
| `LeadOfficer` | `NVARCHAR(100)` | NULL | Officer-in-charge |
| `IsActive` | `BIT` | NOT NULL | Active status flag |

#### 2. `ServiceRequests`
| Column Name | Data Type | Constraints | Description |
|---|---|---|---|
| `Id` | `INT` | PK, Identity | Internal Primary Key |
| `TicketCode` | `NVARCHAR(30)` | UNIQUE, NOT NULL | Reference Code (e.g., `SC-2026-1001`) |
| `Title` | `NVARCHAR(150)` | NOT NULL | Problem summary |
| `Description` | `NVARCHAR(1500)`| NOT NULL | Detailed issue breakdown |
| `CampusServiceId` | `INT` | FK -> CampusServices | Foreign Key link |
| `RequesterName` | `NVARCHAR(100)` | NOT NULL | Student / Faculty name |
| `RequesterRole` | `INT` | NOT NULL | Enum: Student(1), Faculty(2), Staff(3) |
| `RequesterId` | `NVARCHAR(30)` | NOT NULL | Roll Number / Employee ID |
| `RequesterEmail` | `NVARCHAR(120)` | NOT NULL | Contact email address |
| `RequesterPhone` | `NVARCHAR(20)` | NOT NULL | Contact phone number |
| `CampusBuilding` | `NVARCHAR(100)` | NOT NULL | Academic Block / Hostel |
| `RoomOrArea` | `NVARCHAR(100)` | NOT NULL | Room number, desk, or lab |
| `Priority` | `INT` | NOT NULL | Low(1), Medium(2), High(3), Critical(4) |
| `Status` | `INT` | NOT NULL | Submitted(1), Assigned(2), InProgress(3), Resolved(4), Closed(5) |
| `AssignedTechnician`| `NVARCHAR(100)`| NULL | Assigned staff / engineer |
| `TechnicianNotes` | `NVARCHAR(1000)`| NULL | Diagnostic & repair work log |
| `ResolutionSummary`| `NVARCHAR(1000)`| NULL | Formal fix explanation |
| `CreatedAt` | `DATETIME2` | NOT NULL | Creation timestamp (UTC) |
| `ResolvedAt` | `DATETIME2` | NULL | Resolution completion timestamp |
| `StudentRating` | `INT` | NULL | Requester rating (1 to 5 stars) |
| `StudentFeedback` | `NVARCHAR(500)` | NULL | Requester review comments |

#### 3. `Facilities` & `FacilityBookings`
- **`Facilities`**: Smart auditoriums, innovation hubs, and AI labs with capacity and equipment specs.
- **`FacilityBookings`**: Meeting/workshop reservations with start and end times, organizers, and attendee counts.

---

## 🌐 RESTful Web API Specification

All API endpoints return a standardized JSON response envelope:
```json
{
  "success": true,
  "message": "Operation status description",
  "data": { ... },
  "timestamp": "2026-11-27T05:53:15Z"
}
```

### Endpoints Reference Table

| HTTP Method | Route | Description | Status Codes |
|---|---|---|---|
| `GET` | `/api/v1/analytics/stats` | Live KPI stats (total, pending, resolved, ratings) | `200 OK` |
| `GET` | `/api/v1/analytics/services` | Campus services catalog with SLAs | `200 OK` |
| `GET` | `/api/v1/servicerequests` | Query tickets with filters (`searchTerm`, `status`, `priority`) | `200 OK` |
| `GET` | `/api/v1/servicerequests/{id}` | Get ticket details by primary key ID | `200 OK`, `404 Not Found` |
| `GET` | `/api/v1/servicerequests/track/{ticketCode}` | Instant lookup by code (e.g. `SC-2026-1001`) | `200 OK`, `404 Not Found` |
| `POST` | `/api/v1/servicerequests` | Submit a new ticket with automatic ticket code | `201 Created`, `400 Bad Request` |
| `PUT` | `/api/v1/servicerequests/{id}/status` | Update status, assign technician, add work notes | `200 OK`, `400 Bad Request` |
| `POST` | `/api/v1/servicerequests/{id}/feedback` | Submit student satisfaction rating (1-5 stars) | `200 OK`, `400 Bad Request` |
| `DELETE` | `/api/v1/servicerequests/{id}` | Remove a ticket | `200 OK`, `404 Not Found` |
| `GET` | `/api/v1/facilities` | List smart campus facilities & availability | `200 OK` |
| `POST` | `/api/v1/facilities/book` | Reserve room / seminar hall | `201 Created`, `400 Bad Request` |
| `GET` | `/api/v1/facilities/bookings` | List active and upcoming facility reservations | `200 OK` |

---

## 🖥️ MVC Web Application Features

1. **Operations Dashboard (`/`)**:
   - Real-time KPI summary widgets (Total Requests, Pending, In Progress, Resolved).
   - Interactive Quick Ticket Tracker widget.
   - Campus Service Catalog cards with turnaround SLAs.
   - Recent live service requests with status and priority badges.
2. **Service Request Submission (`/ServiceRequests/Create`)**:
   - Comprehensive model validation (Data Annotations) on both client and server sides.
   - Dynamic selection of responsible department and campus buildings.
3. **Detailed Ticket Lifecycle View (`/ServiceRequests/Details/{id}`)**:
   - Visual 5-step lifecycle stepper: `Submitted` ➔ `Assigned` ➔ `In Progress` ➔ `Resolved` ➔ `Closed`.
   - Complete technician audit notes and resolution summary.
   - Interactive 5-star rating and feedback form upon ticket resolution.
4. **Ticket Tracking with Asynchronous API Integration (`/ServiceRequests/Track`)**:
   - Search by reference code.
   - **Live API Refresh button** powered by AJAX `fetch(/api/v1/servicerequests/track/...)` to demonstrate cross-layer MVC + Web API integration.
5. **Smart Facility Booking (`/Facilities` & `/Facilities/Book`)**:
   - Browse smart facilities with capacity, equipment lists, and availability status.
   - Reserve rooms with time conflict validation.

---

## 🚀 How to Run the Project

### Prerequisites
- **.NET SDK 10.0** (or .NET 8.0/9.0+)
- PowerShell (Windows 10/11)

### Option 1: Quick Command Line Run
```powershell
# Navigate into the project folder
cd SmartCampusPortal

# Run the ASP.NET Core project
dotnet run --launch-profile http
```
- Open browser at: **`http://localhost:5240`**
- Interactive Scalar REST API Docs: **`http://localhost:5240/scalar/v1`**

---

### Option 2: Run Automated Verification Tests
We provide a complete automated test runner script that tests both MVC and API layers:
```powershell
# From the Practical-11 Smart campus service directory:
powershell -ExecutionPolicy Bypass -File .\test-portal.ps1
```

#### Test Suite Verification Output:
```text
=================================================================
 Practical 11: Smart Campus Service Portal - Automated Test Run
 Feature Extension: Integrating MVC + Database (EF Core) + Web API
 Base URL: http://localhost:5240
=================================================================

[1/11] Starting ASP.NET Core Server (MVC + API + DB)...
Portal is online and database is initialized with seed data!

[2/11] Testing MVC Dashboard: GET / ...
  [MVC] Dashboard Rendered Successfully (HTTP 200)

[3/11] Testing REST API: GET /api/v1/analytics/stats ...
  Success: True | Total Tickets: 4 | Pending: 2 | Resolved: 1

[4/11] Testing Database Catalog: GET /api/v1/analytics/services ...
  Active Services in DB: 6

[5/11] Testing Ticket Retrieval: GET /api/v1/servicerequests ...
  Retrieved 4 tickets from SQLite Database.

[6/11] Testing Ticket Code Lookup: GET /api/v1/servicerequests/track/SC-2026-1001 ...
  Found Ticket: SC-2026-1001 | Requester: Aarav Kulkarni | Status: InProgress

[7/11] Testing POST /api/v1/servicerequests (Creating Ticket) ...
  Ticket Created! Code: SC-2026-1005 (ID: 5) - Status: Submitted

[8/11] Testing PUT /api/v1/servicerequests/5/status (Dispatching Technician) ...
  Updated Status: InProgress | Tech: Ramesh Patil (Electrical Division)

[9/11] Testing POST /api/v1/servicerequests/5/feedback (Student Rating) ...
  Feedback recorded: 5 Stars - 'Quick turnaround within 30 minutes! Thanks team.'

[10/11] Testing Smart Facilities: GET /api/v1/facilities & POST /api/v1/facilities/book ...
  Available Smart Facilities: 4
  Facility Reservation Confirmed! Code: BK-2026-502

[11/11] Testing OpenAPI Specification: GET /openapi/v1.json ...
  OpenAPI Spec Status: OK

=================================================================
 ALL 11 VERIFICATION TESTS PASSED SUCCESSFULLY!
 Practical 11: Feature Extension (MVC + DB + API) is 100% Complete.
=================================================================
```

---

## 📂 Project Directory Structure

```text
Practical-11 Smart campus service/
├── README.md                                  # Comprehensive documentation
├── SmartCampusDB.sql                          # SQL Server DDL/DML database script
├── test-portal.ps1                            # Automated PowerShell test runner
└── SmartCampusPortal/
    ├── appsettings.json                       # DB connection string & log configuration
    ├── Program.cs                             # App bootstrapping, DI, EF Core, OpenAPI
    ├── SmartCampusPortal.csproj               # Project dependencies (.NET 10)
    ├── SmartCampusPortal.http                 # Visual Studio / VS Code REST test file
    ├── smartcampus.db                         # SQLite persistent database file
    ├── Controllers/
    │   ├── HomeController.cs                  # MVC Dashboard & Architecture views
    │   ├── ServiceRequestsController.cs       # MVC Service Request workflow
    │   ├── FacilitiesController.cs            # MVC Facility booking workflow
    │   └── Api/
    │       ├── ServiceRequestsController.cs   # RESTful Service Requests API
    │       ├── FacilitiesController.cs        # RESTful Facilities API
    │       └── AnalyticsController.cs         # RESTful Statistics & Catalog API
    ├── Data/
    │   ├── SmartCampusDbContext.cs            # EF Core DbContext with relational mapping
    │   └── DbInitializer.cs                   # Automatic database seeding logic
    ├── DTOs/
    │   └── CampusDtos.cs                      # Request/Response Data Transfer Objects
    ├── Models/
    │   ├── ApiResponse.cs                     # Generic JSON response wrapper
    │   ├── CampusService.cs                   # Catalog entity model
    │   ├── Facility.cs                        # Smart room entity model
    │   ├── FacilityBooking.cs                 # Room booking entity model
    │   ├── ServiceRequest.cs                  # Service ticket entity model
    │   ├── Enums.cs                           # Priority, Status, Role enumerations
    │   └── ViewModels.cs                      # Strongly-typed MVC ViewModels
    ├── Services/
    │   ├── ICampusServices.cs                 # Service interfaces
    │   └── CampusServices.cs                  # Business logic implementation
    └── Views/
        ├── _ViewImports.cshtml
        ├── _ViewStart.cshtml
        ├── Shared/
        │   └── _Layout.cshtml                 # Responsive navbar & footer layout
        ├── Home/
        │   ├── Index.cshtml                   # Operational Dashboard
        │   └── Architecture.cshtml            # 3-tier architectural blueprint
        ├── ServiceRequests/
        │   ├── Index.cshtml                   # Filterable tickets grid
        │   ├── Create.cshtml                  # Ticket submission form
        │   ├── Details.cshtml                 # Progress stepper & review form
        │   ├── Manage.cshtml                  # Technician dispatch & status update
        │   └── Track.cshtml                   # Live AJAX ticket tracking
        └── Facilities/
            ├── Index.cshtml                   # Smart rooms showcase
            ├── Book.cshtml                    # Room reservation form
            └── Bookings.cshtml                # Scheduled events table
```

---

## 🎓 University Lab Evaluation / Viva Voce Q&A

### Q1: What is the main advantage of integrating MVC and Web API in the same ASP.NET Core project?
> **Answer**: ASP.NET Core features a unified framework where controllers can return server-rendered HTML views (`View()`) or machine-readable JSON data (`Ok()`, `CreatedAtAction()`). This provides the best of both worlds: search-engine friendly and accessible web pages for human users via MVC, alongside decoupled JSON endpoints that power mobile applications, IoT campus kiosks, and asynchronous client-side AJAX updates.

### Q2: How does Entity Framework Core manage database creation and initial seeding in this project?
> **Answer**: We use `context.Database.EnsureCreated()` within `DbInitializer.Initialize(context)` during application startup (in `Program.cs` via an `IServiceScope`). If the database does not exist, EF Core creates the schema according to the entity configurations in `SmartCampusDbContext`. It then checks `context.CampusServices.Any()` and seeds default service departments, smart rooms, and tickets.

### Q3: Why do we use Data Transfer Objects (DTOs) instead of exposing EF Core entity models directly in APIs?
> **Answer**: DTOs prevent over-posting and mass-assignment vulnerabilities, decouple the internal database schema from the public API contract, allow customized validation rules per operation (e.g. `ServiceRequestCreateDto` versus `ServiceRequestUpdateStatusDto`), and prevent circular reference serialization loops caused by bidirectional EF Core navigation properties.

### Q4: How is circular reference handled when serializing EF Core models to JSON in ASP.NET Core?
> **Answer**: In `Program.cs`, we configure:
> ```csharp
> builder.Services.AddControllersWithViews()
>     .AddJsonOptions(options => {
>         options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
>     });
> ```
> This informs `System.Text.Json` to ignore cyclic references between parent and child navigation properties (such as `CampusService.ServiceRequests` and `ServiceRequest.CampusService`).

### Q5: How does the client-side Razor View interact with the Web API?
> **Answer**: In `Views/ServiceRequests/Track.cshtml`, we have an asynchronous JavaScript function `refreshViaApi(ticketCode)` that calls `fetch('/api/v1/servicerequests/track/' + ticketCode)`. When the JSON response arrives, it updates the DOM (badge color, technician name, and timestamps) without causing a full page refresh.

### Q6: What is the difference between `AddScoped`, `AddTransient`, and `AddSingleton` in ASP.NET Core?
> **Answer**:
> - **`AddScoped`** (used for `SmartCampusDbContext` and our services): Created once per HTTP request and shared across all components processing that request.
> - **`AddTransient`**: A new instance is created every time it is requested.
> - **`AddSingleton`**: Created once the first time it is requested and persists throughout the lifetime of the application process.

### Q7: What role does `[ValidateAntiForgeryToken]` play in MVC forms?
> **Answer**: It guards against Cross-Site Request Forgery (CSRF) attacks. The server injects a hidden cryptographic token into the form via `@Html.AntiForgeryToken()`, and verifies that incoming POST submissions match the session cookie token before executing sensitive state changes.

### Q8: What HTTP status codes are returned by the REST API and what do they signify?
> **Answer**:
> - **`200 OK`**: Successful query retrieval (`GET`) or mutation (`PUT`).
> - **`201 Created`**: Resource created successfully (`POST`), accompanied by a `Location` header pointing to the new entity.
> - **`400 Bad Request`**: Validation failure (e.g. missing required fields or invalid date ranges).
> - **`404 Not Found`**: The requested ticket or facility ID does not exist.

### Q9: What is Scalar and how does it compare to Swagger UI?
> **Answer**: Scalar is a modern, responsive, open-source API reference viewer for OpenAPI specifications in .NET 9 and 10. It integrates seamlessly via `Scalar.AspNetCore` and `app.MapScalarApiReference()`, offering faster load times, search, dark mode, and multi-language code snippets.

### Q10: How can this application be switched from SQLite to Microsoft SQL Server in production?
> **Answer**:
> 1. In `appsettings.json`, update `"DefaultConnection"` to point to the SQL Server connection string (e.g., `Server=localhost;Database=SmartCampusDB;Trusted_Connection=True;TrustServerCertificate=True`).
> 2. Replace the package reference `Microsoft.EntityFrameworkCore.Sqlite` with `Microsoft.EntityFrameworkCore.SqlServer`.
> 3. In `Program.cs`, replace `options.UseSqlite(...)` with `options.UseSqlServer(...)`.
> 4. Alternatively, execute the provided `SmartCampusDB.sql` script directly in SQL Server Management Studio (SSMS).
