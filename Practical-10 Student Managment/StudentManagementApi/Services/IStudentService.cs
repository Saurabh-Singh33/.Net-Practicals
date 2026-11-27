using StudentManagementApi.Models;

namespace StudentManagementApi.Services;

public interface IStudentService
{
    Task<IEnumerable<Student>> GetAllStudentsAsync(string? course = null, string? search = null);
    Task<Student?> GetStudentByIdAsync(int id);
    Task<Student?> GetStudentByRollNumberAsync(string rollNumber);
    Task<Student> CreateStudentAsync(CreateStudentDto dto);
    Task<Student?> UpdateStudentAsync(int id, UpdateStudentDto dto);
    Task<bool> DeleteStudentAsync(int id);
    Task<StudentStatsDto> GetStatsAsync();
}
