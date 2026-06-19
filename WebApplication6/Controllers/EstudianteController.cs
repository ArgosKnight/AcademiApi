using Microsoft.AspNetCore.Mvc;
using WebApplication6.Data;
using WebApplication6.Models;
using WebApplication6.Request;
using WebApplication6.Response;

namespace WebApplication6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstudiantesController : ControllerBase
    {
        private readonly AcademiaDbContext _context;

        public EstudiantesController(AcademiaDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult RegistrarEstudiante(
            EstudianteRequest request)
        {
            try
            {
                var estudiante = new Estudiante
                {
                    Nombres = request.Nombres,
                    Apellidos = request.Apellidos,
                    Correo = request.Correo,
                    Telefono = request.Telefono
                };

                _context.Estudiantes.Add(estudiante);
                _context.SaveChanges();

                return Ok("Estudiante registrado correctamente");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public ActionResult<List<EstudianteResponse>> ObtenerTodos()
        {
            var estudiantes = _context.Estudiantes.ToList();

            var response = estudiantes.Select(e =>
                new EstudianteResponse
                {
                    Nombres = e.Nombres,
                    Apellidos = e.Apellidos,
                    Correo = e.Correo,
                    Telefono = e.Telefono
                }).ToList();

            return Ok(response);
        }

        [HttpGet("{id}")]
        public ActionResult<EstudianteResponse> ObtenerPorId(int id)
        {
            var estudiante = _context.Estudiantes
                .FirstOrDefault(e => e.EstudianteId == id);

            if (estudiante == null)
            {
                return NotFound("Estudiante no encontrado");
            }

            var response = new EstudianteResponse
            {
                Nombres = estudiante.Nombres,
                Apellidos = estudiante.Apellidos,
                Correo = estudiante.Correo,
                Telefono = estudiante.Telefono
            };

            return Ok(response);
        }
    }
}