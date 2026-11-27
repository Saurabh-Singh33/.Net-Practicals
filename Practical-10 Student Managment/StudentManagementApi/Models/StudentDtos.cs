using System.ComponentModel.DataAnnotations;

namespace StudentManagementApi.Models;

public class CreateStudentDto
{
    [Required(ErrorMessage = "Roll number is required")]
    [StringLength(20, MinimumLength = 3, ErrorMessage = "Roll number must be between 3 and 20 characters")]
    public string RollNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "First name is required")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "First name must be between 2 and 50 characters")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Last name must be between 2 and 50 characters")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address format")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Course is required")]
    [StringLength(50, ErrorMessage = "Course name cannot exceed 50 characters")]
    public string Course { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "Academic year must be between 1 and 5")]
    public int Year { get; set; }

    [Range(0.0, 10.0, ErrorMessage = "GPA must be between 0.0 and 10.0")]
    public double Gpa { get; set; }
}

public class UpdateStudentDto
{
    [Required(ErrorMessage = "First name is required")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "First name must be between 2 and 50 characters")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Last name must be between 2 and 50 characters")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address format")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Course is required")]
    [StringLength(50, ErrorMessage = "Course name cannot exceed 50 characters")]
    public string Course { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "Academic year must be between 1 and 5")]
    public int Year { get; set; }

    [Range(0.0, 10.0, ErrorMessage = "GPA must be between 0.0 and 10.0")]
    public double Gpa { get; set; }

    public bool IsActive { get; set; } = true;
}

public class StudentStatsDto
{
    public int TotalStudents { get; set; }
    public int ActiveStudents { get; set; }
    public double AverageGpa { get; set; }
    public Dictionary<string, int> StudentsByCourse { get; set; } = new();
}
