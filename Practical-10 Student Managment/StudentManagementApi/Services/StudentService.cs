using System.Collections.Concurrent;
using StudentManagementApi.Models;

namespace StudentManagementApi.Services;

public class StudentService : IStudentService
{
    private readonly ConcurrentDictionary<int, Student> _students = new();
    private int _nextId = 1;
    private readonly object _lock = new();

    public StudentService()
    {
        SeedSampleData();
    }

    private void SeedSampleData()
    {
        var sampleStudents = new List<Student>
        {
            new()
            {
                Id = 1,
                RollNumber = "CS2026-001",
                FirstName = "Aarav",
                LastName = "Sharma",
                Email = "aarav.sharma@example.edu",
                Course = "Computer Science",
                Year = 3,
                Gpa = 9.2,
                EnrollmentDate = new DateTime(2023, 8, 1),
                IsActive = true
            },
            new()
            {
                Id = 2,
                RollNumber = "IT2026-015",
                FirstName = "Priya",
                LastName = "Patel",
                Email = "priya.patel@example.edu",
                Course = "Information Technology",
                Year = 2,
                Gpa = 8.8,
                EnrollmentDate = new DateTime(2024, 8, 1),
                IsActive = true
            },
            new()
            {
                Id = 3,
                RollNumber = "DS2026-030",
                FirstName = "Rohan",
                LastName = "Mehta",
                Email = "rohan.mehta@example.edu",
                Course = "Data Science",
                Year = 4,
                Gpa = 9.5,
                EnrollmentDate = new DateTime(2022, 8, 1),
                IsActive = true
            },
            new()
            {
                Id = 4,
                RollNumber = "CS2026-042",
                FirstName = "Ananya",
                LastName = "Iyer",
                Email = "ananya.iyer@example.edu",
                Course = "Computer Science",
                Year = 1,
                Gpa = 8.4,
                EnrollmentDate = new DateTime(2025, 8, 1),
                IsActive = true
            }
        };

        foreach (var student in sampleStudents)
        {
            _students[student.Id] = student;
            if (student.Id >= _nextId)
            {
                _nextId = student.Id + 1;
            }
        }
    }

    public Task<IEnumerable<Student>> GetAllStudentsAsync(string? course = null, string? search = null)
    {
        var query = _students.Values.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(course))
        {
            query = query.Where(s => s.Course.Equals(course, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(s =>
                s.FirstName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                s.LastName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                s.RollNumber.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                s.Email.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        return Task.FromResult<IEnumerable<Student>>(query.OrderBy(s => s.Id).ToList());
    }

    public Task<Student?> GetStudentByIdAsync(int id)
    {
        _students.TryGetValue(id, out var student);
        return Task.FromResult(student);
    }

    public Task<Student?> GetStudentByRollNumberAsync(string rollNumber)
    {
        var student = _students.Values.FirstOrDefault(s =>
            s.RollNumber.Equals(rollNumber, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(student);
    }

    public Task<Student> CreateStudentAsync(CreateStudentDto dto)
    {
        int newId;
        lock (_lock)
        {
            newId = _nextId++;
        }

        var student = new Student
        {
            Id = newId,
            RollNumber = dto.RollNumber.Trim().ToUpperInvariant(),
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Email = dto.Email.Trim().ToLowerInvariant(),
            Course = dto.Course.Trim(),
            Year = dto.Year,
            Gpa = dto.Gpa,
            EnrollmentDate = DateTime.UtcNow,
            IsActive = true
        };

        _students[newId] = student;
        return Task.FromResult(student);
    }

    public Task<Student?> UpdateStudentAsync(int id, UpdateStudentDto dto)
    {
        if (!_students.TryGetValue(id, out var existing))
        {
            return Task.FromResult<Student?>(null);
        }

        existing.FirstName = dto.FirstName.Trim();
        existing.LastName = dto.LastName.Trim();
        existing.Email = dto.Email.Trim().ToLowerInvariant();
        existing.Course = dto.Course.Trim();
        existing.Year = dto.Year;
        existing.Gpa = dto.Gpa;
        existing.IsActive = dto.IsActive;

        return Task.FromResult<Student?>(existing);
    }

    public Task<bool> DeleteStudentAsync(int id)
    {
        var removed = _students.TryRemove(id, out _);
        return Task.FromResult(removed);
    }

    public Task<StudentStatsDto> GetStatsAsync()
    {
        var students = _students.Values.ToList();
        var stats = new StudentStatsDto
        {
            TotalStudents = students.Count,
            ActiveStudents = students.Count(s => s.IsActive),
            AverageGpa = students.Count != 0 ? Math.Round(students.Average(s => s.Gpa), 2) : 0,
            StudentsByCourse = students
                .GroupBy(s => s.Course, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.Count())
        };

        return Task.FromResult(stats);
    }
}
