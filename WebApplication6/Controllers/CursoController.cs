using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication6.Data;
using WebApplication6.Models;
using WebApplication6.Request;
using WebApplication6.Response;

namespace WebApplication6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CursosController : ControllerBase
    {
        private readonly AcademiaDbContext _context;

        public CursosController(AcademiaDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult RegistrarCurso(CursoRequest request)
        {
            var instructor = _context.Instructores
                .FirstOrDefault(i => i.InstructorId == request.InstructorId);

            if (instructor == null)
                return BadRequest("Instructor no existe");

            var curso = new Curso
            {
                Nombre = request.Nombre,
                Descripcion = request.Descripcion,
                Precio = request.Precio,
                InstructorId = request.InstructorId
            };

            _context.Cursos.Add(curso);
            _context.SaveChanges();

            return Ok("Curso registrado correctamente");
        }

        [HttpGet]
        public IActionResult ObtenerTodos()
        {
            var response = _context.Cursos
                .Include(c => c.Instructor)
                .Select(c => new CursoResponse
                {
                    Nombre = c.Nombre,
                    Descripcion = c.Descripcion,
                    Precio = c.Precio,
                    Instructor = c.Instructor.Nombres
                })
                .ToList();

            return Ok(response);
        }

        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(int id)
        {
            var curso = _context.Cursos
                .Include(c => c.Instructor)
                .FirstOrDefault(c => c.CursoId == id);

            if (curso == null)
                return NotFound("Curso no encontrado");

            return Ok(new CursoResponse
            {
                Nombre = curso.Nombre,
                Descripcion = curso.Descripcion,
                Precio = curso.Precio,
                Instructor = curso.Instructor.Nombres
            });
        }
    }
}