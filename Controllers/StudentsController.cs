using Microsoft.AspNetCore.Mvc;
using StudentLoggingAPI.Models;

namespace StudentLoggingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(ILogger<StudentsController> logger)
        {
            _logger = logger;
        }

        // Sample student data
        private static List<Student> students = new List<Student>
        {
            new Student
            {
                StudentId = 1,
                Name = "Barath",
                Department = "AI & DS"
            },
            new Student
            {
                StudentId = 2,
                Name = "Arun",
                Department = "CSE"
            },
            new Student
            {
                StudentId = 3,
                Name = "Kumar",
                Department = "ECE"
            }
        };

        // GET: api/students/1
        [HttpGet("{id}")]
        public ActionResult<Student> GetStudent(int id)
        {
            try
            {
                // Simulate an unexpected error for testing
                if (id == 500)
                {
                    throw new InvalidOperationException(
                        "Simulated unexpected error."
                    );
                }

                var student = students.FirstOrDefault(
                    s => s.StudentId == id
                );

                if (student == null)
                {
                    _logger.LogWarning(
                        "Student not found. StudentId: {StudentId}",
                        id
                    );

                    return NotFound(
                        $"Student with ID {id} not found."
                    );
                }

                _logger.LogInformation(
                    "Student retrieved successfully. StudentId: {StudentId}, StudentName: {StudentName}",
                    student.StudentId,
                    student.Name
                );

                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unexpected error while retrieving student. StudentId: {StudentId}",
                    id
                );

                return StatusCode(
                    500,
                    "An unexpected error occurred."
                );
            }
        }
    }
}