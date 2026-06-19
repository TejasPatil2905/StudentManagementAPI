using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementAPI1.Data;
using StudentManagementAPI1.DTOs;
using StudentManagementAPI1.Models;
using System.Security.Claims;

namespace StudentManagementAPI1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]   // <-- Pura controller protected hai, JWT zaroori hai
    public class StudentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentsController(AppDbContext context)
        {
            _context = context;
        }

        // Helper: JWT token se current logged-in user ka Id nikalna
        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim!);
        }

        // 1. GET: api/students -> List all students
        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _context.Students
                .Include(s => s.CreatedByUser)
                .Select(s => new StudentResponseDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Email = s.Email,
                    Phone = s.Phone,
                    CreatedBy = s.CreatedBy,
                    CreatedByName = s.CreatedByUser != null ? s.CreatedByUser.FullName : null,
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt
                })
                .ToListAsync();

            return Ok(students);
        }

        // 2. GET: api/students/5 -> Get student details
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var student = await _context.Students
                .Include(s => s.CreatedByUser)
                .Where(s => s.Id == id)
                .Select(s => new StudentResponseDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Email = s.Email,
                    Phone = s.Phone,
                    CreatedBy = s.CreatedBy,
                    CreatedByName = s.CreatedByUser != null ? s.CreatedByUser.FullName : null,
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt
                })
                .FirstOrDefaultAsync();

            if (student == null)
                return NotFound($"Student with Id {id} not found");

            return Ok(student);
        }

        // 3. POST: api/students -> Add new student
        [HttpPost]
        public async Task<IActionResult> AddStudent(StudentDto dto)
        {
            var student = new Student
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                CreatedBy = GetCurrentUserId(),   // <-- JWT token se aaya hua user id
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetStudentById), new { id = student.Id }, student);
        }

        // 4. PUT: api/students/5 -> Edit student
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, StudentDto dto)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
                return NotFound($"Student with Id {id} not found");

            student.Name = dto.Name;
            student.Email = dto.Email;
            student.Phone = dto.Phone;
            student.UpdatedAt = DateTime.UtcNow;   // <-- update timestamp refresh

            await _context.SaveChangesAsync();

            return Ok(student);
        }

        // 5. DELETE: api/students/5 -> Delete student
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
                return NotFound($"Student with Id {id} not found");

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return Ok($"Student with Id {id} deleted successfully");
        }
    }
}