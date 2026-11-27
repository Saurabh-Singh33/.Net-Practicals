# Practical 10: Student Management REST API using ASP.NET Core with Middleware

## 📌 Project Overview
This practical demonstrates the development of a production-grade **Student Management RESTful API** using **ASP.NET Core (.NET 10)**. It emphasizes software design principles, clean layered architecture, model validation, dependency injection, and crucially, custom **HTTP Middleware components** integrated into the request/response pipeline.

---

## 🎯 Objectives
1. Implement standard RESTful API endpoints following HTTP semantics (`GET`, `POST`, `PUT`, `DELETE`).
2. Implement and configure **Custom ASP.NET Core Middleware**:
   - **Global Exception Middleware**: Centralized error handling returning consistent JSON responses and shielding internal implementation details.
   - **Correlation ID Middleware**: Assigns and propagates a unique trace ID (`X-Correlation-Id`) across HTTP request and response headers.
   - **Request Logging & Timing Middleware**: Measures performance duration in milliseconds, injects `X-Response-Time-Ms`, and logs inbound/outbound traffic.
3. Apply Dependency Injection (DI) using `IStudentService` and `StudentService`.
4. Apply Model Data Annotations (`[Required]`, `[EmailAddress]`, `[Range]`, `[StringLength]`) for automated request validation.
5. Provide interactive API testing through **OpenAPI (Scalar UI)** and Visual Studio / VS Code `.http` files.

---

## 🏗️ Architecture & Middleware Pipeline

### Request / Response Execution Pipeline

```text
Incoming HTTP Request
       │
       ▼
┌────────────────────────────────────────┐
│ 1. GlobalExceptionMiddleware           │  <-- Catches unhandled exceptions from downstream
└──────────────────┬─────────────────────┘
                   │
                   ▼
┌────────────────────────────────────────┐
│ 2. CorrelationIdMiddleware             │  <-- Assigns/passes X-Correlation-Id header
└──────────────────┬─────────────────────┘
                   │
                   ▼
┌────────────────────────────────────────┐
│ 3. RequestLoggingMiddleware            │  <-- Measures elapsed ms, injects X-Response-Time-Ms
└──────────────────┬─────────────────────┘
                   │
                   ▼
┌────────────────────────────────────────┐
│ 4. Routing & Controller Endpoint       │  <-- StudentsController executes business logic
└──────────────────┬─────────────────────┘
                   │
                   ▼
            Outgoing Response (traverses back through middleware pipeline)
```

---

## 📂 Project Structure

```text
Practical-10 Student Managment/
├── test-api.ps1                             # Automated PowerShell test runner
├── README.md                                # Comprehensive documentation
└── StudentManagementApi/
    ├── Controllers/
    │   └── StudentsController.cs            # REST API Controller endpoints
    ├── Middleware/
    │   ├── CorrelationIdMiddleware.cs       # Custom Correlation ID tracking
    │   ├── GlobalExceptionMiddleware.cs     # Centralized exception handling
    │   ├── RequestLoggingMiddleware.cs      # Performance & request logging
    │   └── MiddlewareExtensions.cs          # Pipeline extension methods
    ├── Models/
    │   ├── Student.cs                       # Core Student entity
    │   ├── StudentDtos.cs                   # CreateStudentDto, UpdateStudentDto, StudentStatsDto
    │   └── ApiResponse.cs                   # Generic standardized response wrapper
    ├── Services/
    │   ├── IStudentService.cs               # Service interface for student operations
    │   └── StudentService.cs                # Thread-safe in-memory repository implementation
    ├── Program.cs                           # App startup, DI, and middleware pipeline config
    ├── StudentManagementApi.csproj          # Project dependencies (.NET 10, Scalar.AspNetCore)
    └── StudentManagementApi.http            # HTTP request test suite for IDEs
```

---

## 🌐 REST API Endpoints Specification

| Method | Endpoint | Description | Status Codes |
|---|---|---|---|
| `GET` | `/api/students` | Get all students (supports `?course=` and `?search=`) | `200 OK` |
| `GET` | `/api/students/{id}` | Get student by numeric ID | `200 OK`, `404 Not Found` |
| `GET` | `/api/students/roll/{rollNumber}` | Get student by Roll Number | `200 OK`, `404 Not Found` |
| `GET` | `/api/students/stats` | Get total count, active count, average GPA, course breakdown | `200 OK` |
| `POST` | `/api/students` | Enroll / Create a new student record | `201 Created`, `400 Bad Request`, `409 Conflict` |
| `PUT` | `/api/students/{id}` | Update existing student record | `200 OK`, `400 Bad Request`, `404 Not Found` |
| `DELETE` | `/api/students/{id}` | Delete a student record | `204 NoContent`, `404 Not Found` |
| `GET` | `/api/students/test-exception` | Deliberately throws exception to verify `GlobalExceptionMiddleware` | `500 Internal Server Error` |

---

## 🚀 How to Run and Test

### 1. Run the API Server
Open a terminal in the project directory:
```powershell
cd "c:\.Net-Practicals\Practical-10 Student Managment\StudentManagementApi"
dotnet run --launch-profile http
```
The server will start listening at:
- **Base URL:** `http://localhost:5115`
- **Interactive OpenAPI Documentation (Scalar UI):** `http://localhost:5115/scalar/v1`
- **OpenAPI Schema:** `http://localhost:5115/openapi/v1.json`

### 2. Run Automated Verification Test Suite
Run the included PowerShell test runner from the root folder:
```powershell
powershell -ExecutionPolicy Bypass -File .\test-api.ps1
```
This tests all CRUD operations, error scenarios (404, 400), custom middleware headers (`X-Correlation-Id`, `X-Response-Time-Ms`), and the global exception handler.

### 3. Test using `.http` File
Open [StudentManagementApi.http](file:///c:/.Net-Practicals/Practical-10%20Student%20Managment/StudentManagementApi/StudentManagementApi.http) in Visual Studio or VS Code (with REST Client extension) and click **Send Request** on each sample query.

---

## 📝 Sample Request & Response Payloads

### 1. Create Student (`POST /api/students`)
**Request Body:**
```json
{
  "rollNumber": "AIML2026-055",
  "firstName": "Vikram",
  "lastName": "Aditya",
  "email": "vikram.aditya@example.edu",
  "course": "AI & Machine Learning",
  "year": 2,
  "gpa": 9.4
}
```

**Response (`201 Created` with `Location` header):**
```json
{
  "success": true,
  "message": "Student enrolled successfully",
  "data": {
    "id": 5,
    "rollNumber": "AIML2026-055",
    "firstName": "Vikram",
    "lastName": "Aditya",
    "email": "vikram.aditya@example.edu",
    "course": "AI & Machine Learning",
    "year": 2,
    "gpa": 9.4,
    "enrollmentDate": "2026-11-27T04:40:00Z",
    "isActive": true
  },
  "timestamp": "2026-11-27T04:40:00.123Z"
}
```

### 2. Error Response handled by `GlobalExceptionMiddleware`
When an unhandled exception occurs (e.g., calling `GET /api/students/test-exception`):
```json
{
  "statusCode": 500,
  "message": "An unexpected error occurred while processing your request.",
  "correlationId": "8b5f3a027c4b4ce88d1d8ef3fbf11516",
  "error": "Demonstration: Custom GlobalExceptionMiddleware successfully intercepted this unhandled exception!",
  "timestamp": "2026-11-27T04:40:05.456Z"
}
```
Notice the `correlationId` matches the HTTP Response header `X-Correlation-Id`, enabling production-grade distributed log correlation.
