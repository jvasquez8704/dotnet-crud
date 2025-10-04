using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentCRUD.Data;
using StudentCRUD.DTOs;
using StudentCRUD.Models;

namespace StudentCRUD.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(ApplicationDbContext context, ILogger<StudentsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/Students
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentResponseDto>>> GetStudents()
        {
            try
            {
                var students = await _context.Students
                    .Select(s => new StudentResponseDto
                    {
                        Id = s.Id,
                        FirstName = s.FirstName,
                        LastName = s.LastName,
                        Email = s.Email,
                        Phone = s.Phone,
                        DateOfBirth = s.DateOfBirth,
                        Major = s.Major,
                        CreatedAt = s.CreatedAt,
                        UpdatedAt = s.UpdatedAt
                    })
                    .ToListAsync();

                return Ok(students);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista de estudiantes");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // GET: api/Students/5
        [HttpGet("{id}")]
        public async Task<ActionResult<StudentResponseDto>> GetStudent(int id)
        {
            try
            {
                var student = await _context.Students.FindAsync(id);

                if (student == null)
                {
                    return NotFound($"Estudiante con ID {id} no encontrado");
                }

                var studentDto = new StudentResponseDto
                {
                    Id = student.Id,
                    FirstName = student.FirstName,
                    LastName = student.LastName,
                    Email = student.Email,
                    Phone = student.Phone,
                    DateOfBirth = student.DateOfBirth,
                    Major = student.Major,
                    CreatedAt = student.CreatedAt,
                    UpdatedAt = student.UpdatedAt
                };

                return Ok(studentDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el estudiante con ID {StudentId}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // POST: api/Students
        [HttpPost]
        public async Task<ActionResult<StudentResponseDto>> CreateStudent(CreateStudentDto createStudentDto)
        {
            try
            {
                // Verificar si el email ya existe
                if (await _context.Students.AnyAsync(s => s.Email == createStudentDto.Email))
                {
                    return BadRequest("Ya existe un estudiante con este email");
                }

                var student = new Student
                {
                    FirstName = createStudentDto.FirstName,
                    LastName = createStudentDto.LastName,
                    Email = createStudentDto.Email,
                    Phone = createStudentDto.Phone,
                    DateOfBirth = createStudentDto.DateOfBirth,
                    Major = createStudentDto.Major,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Students.Add(student);
                await _context.SaveChangesAsync();

                var studentResponse = new StudentResponseDto
                {
                    Id = student.Id,
                    FirstName = student.FirstName,
                    LastName = student.LastName,
                    Email = student.Email,
                    Phone = student.Phone,
                    DateOfBirth = student.DateOfBirth,
                    Major = student.Major,
                    CreatedAt = student.CreatedAt,
                    UpdatedAt = student.UpdatedAt
                };

                return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, studentResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear el estudiante");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // PUT: api/Students/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, UpdateStudentDto updateStudentDto)
        {
            try
            {
                var student = await _context.Students.FindAsync(id);
                if (student == null)
                {
                    return NotFound($"Estudiante con ID {id} no encontrado");
                }

                // Verificar si el email ya existe en otro estudiante
                if (await _context.Students.AnyAsync(s => s.Email == updateStudentDto.Email && s.Id != id))
                {
                    return BadRequest("Ya existe otro estudiante con este email");
                }

                student.FirstName = updateStudentDto.FirstName;
                student.LastName = updateStudentDto.LastName;
                student.Email = updateStudentDto.Email;
                student.Phone = updateStudentDto.Phone;
                student.DateOfBirth = updateStudentDto.DateOfBirth;
                student.Major = updateStudentDto.Major;
                student.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar el estudiante con ID {StudentId}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // DELETE: api/Students/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            try
            {
                var student = await _context.Students.FindAsync(id);
                if (student == null)
                {
                    return NotFound($"Estudiante con ID {id} no encontrado");
                }

                _context.Students.Remove(student);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el estudiante con ID {StudentId}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // GET: api/Students/search?term=juan
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<StudentResponseDto>>> SearchStudents([FromQuery] string term)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(term))
                {
                    return BadRequest("El término de búsqueda no puede estar vacío");
                }

                var students = await _context.Students
                    .Where(s => s.FirstName.Contains(term) || 
                               s.LastName.Contains(term) || 
                               s.Email.Contains(term) ||
                               (s.Major != null && s.Major.Contains(term)))
                    .Select(s => new StudentResponseDto
                    {
                        Id = s.Id,
                        FirstName = s.FirstName,
                        LastName = s.LastName,
                        Email = s.Email,
                        Phone = s.Phone,
                        DateOfBirth = s.DateOfBirth,
                        Major = s.Major,
                        CreatedAt = s.CreatedAt,
                        UpdatedAt = s.UpdatedAt
                    })
                    .ToListAsync();

                return Ok(students);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al buscar estudiantes con el término: {SearchTerm}", term);
                return StatusCode(500, "Error interno del servidor");
            }
        }
    }
}