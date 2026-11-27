using Microsoft.AspNetCore.Mvc;
using StudentManagementApi.Models;
using StudentManagementApi.Services;

namespace StudentManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;
    private readonly ILogger<StudentsController> _logger;

    public StudentsController(IStudentService studentService, ILogger<StudentsController> logger)
    {
        _studentService = studentService;
        _logger = logger;
    }

    /// <summary>
    /// GET /api/students
    /// Retrieves all students, optionally filtered by course or search query.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<Student>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] string? course, [FromQuery] string? search)
    {
        _logger.LogInformation("Fetching students. Course filter: {Course}, Search: {Search}", course, search);
        var students = await _studentService.GetAllStudentsAsync(course, search);
        return Ok(ApiResponse<IEnumerable<Student>>.Ok(students, "Students retrieved successfully"));
    }

    /// <summary>
    /// GET /api/students/stats
    /// Retrieves statistical overview of enrolled students.
    /// </summary>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(ApiResponse<StudentStatsDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStats()
    {
        var stats = await _studentService.GetStatsAsync();
        return Ok(ApiResponse<StudentStatsDto>.Ok(stats, "Student statistics calculated successfully"));
    }

    /// <summary>
    /// GET /api/students/{id}
    /// Retrieves a single student record by numeric ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<Student>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var student = await _studentService.GetStudentByIdAsync(id);
        if (student == null)
        {
            return NotFound(ApiResponse<string>.Fail($"Student with ID {id} was not found."));
        }

        return Ok(ApiResponse<Student>.Ok(student, "Student found"));
    }

    /// <summary>
    /// GET /api/students/roll/{rollNumber}
    /// Retrieves a single student record by Roll Number.
    /// </summary>
    [HttpGet("roll/{rollNumber}")]
    [ProducesResponseType(typeof(ApiResponse<Student>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByRollNumber(string rollNumber)
    {
        var student = await _studentService.GetStudentByRollNumberAsync(rollNumber);
        if (student == null)
        {
            return NotFound(ApiResponse<string>.Fail($"Student with Roll Number '{rollNumber}' was not found."));
        }

        return Ok(ApiResponse<Student>.Ok(student, "Student found"));
    }

    /// <summary>
    /// POST /api/students
    /// Enrolls and creates a new student record.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<Student>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateStudentDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var existing = await _studentService.GetStudentByRollNumberAsync(dto.RollNumber);
        if (existing != null)
        {
            return Conflict(ApiResponse<string>.Fail($"A student with Roll Number '{dto.RollNumber}' already exists."));
        }

        var created = await _studentService.CreateStudentAsync(dto);
        _logger.LogInformation("Created new student record with ID {Id} and Roll Number {RollNumber}", created.Id, created.RollNumber);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            ApiResponse<Student>.Ok(created, "Student enrolled successfully"));
    }

    /// <summary>
    /// PUT /api/students/{id}
    /// Updates an existing student record by ID.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<Student>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateStudentDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var updated = await _studentService.UpdateStudentAsync(id, dto);
        if (updated == null)
        {
            return NotFound(ApiResponse<string>.Fail($"Cannot update: Student with ID {id} does not exist."));
        }

        return Ok(ApiResponse<Student>.Ok(updated, "Student updated successfully"));
    }

    /// <summary>
    /// DELETE /api/students/{id}
    /// Deletes a student record by ID.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _studentService.DeleteStudentAsync(id);
        if (!deleted)
        {
            return NotFound(ApiResponse<string>.Fail($"Cannot delete: Student with ID {id} does not exist."));
        }

        return NoContent();
    }

    /// <summary>
    /// GET /api/students/test-exception
    /// Demonstration endpoint to verify custom GlobalExceptionMiddleware catches unhandled errors.
    /// </summary>
    [HttpGet("test-exception")]
    public IActionResult TestException()
    {
        _logger.LogWarning("Deliberately throwing an unhandled exception for middleware demonstration.");
        throw new InvalidOperationException("Demonstration: Custom GlobalExceptionMiddleware successfully intercepted this unhandled exception!");
    }
}
