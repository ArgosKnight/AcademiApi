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
    public class MatriculasController : ControllerBase
    {
        private readonly AcademiaDbContext _context;

        public MatriculasController(AcademiaDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult RegistrarMatricula(MatriculaRequest request)
        {
            var estudiante = _context.Estudiantes
                .FirstOrDefault(e => e.EstudianteId == request.EstudianteId);

            if (estudiante == null)
                return BadRequest("Estudiante no existe");

            var curso = _context.Cursos
                .FirstOrDefault(c => c.CursoId == request.CursoId);

            if (curso == null)
                return BadRequest("Curso no existe");

            var matricula = new Matricula
            {
                EstudianteId = request.EstudianteId,
                CursoId = request.CursoId,
                FechaMatricula = DateTime.Now
            };

            _context.Matriculas.Add(matricula);
            _context.SaveChanges();

            return Ok("Matrícula registrada correctamente");
        }

        [HttpGet]
        public IActionResult ObtenerTodos()
        {
            var response = _context.Matriculas
                .Include(m => m.Estudiante)
                .Include(m => m.Curso)
                .Select(m => new MatriculaResponse
                {
                    Estudiante = m.Estudiante.Nombres,
                    Curso = m.Curso.Nombre,
                    FechaMatricula = m.FechaMatricula
                })
                .ToList();

            return Ok(response);
        }

        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(int id)
        {
            var matricula = _context.Matriculas
                .Include(m => m.Estudiante)
                .Include(m => m.Curso)
                .FirstOrDefault(m => m.MatriculaId == id);

            if (matricula == null)
                return NotFound("Matrícula no encontrada");

            return Ok(new MatriculaResponse
            {
                Estudiante = matricula.Estudiante.Nombres,
                Curso = matricula.Curso.Nombre,
                FechaMatricula = matricula.FechaMatricula
            });
        }
    }
}