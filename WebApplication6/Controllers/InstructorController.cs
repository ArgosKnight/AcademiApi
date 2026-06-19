using Microsoft.AspNetCore.Mvc;
using WebApplication6.Data;
using WebApplication6.Models;
using WebApplication6.Request;
using WebApplication6.Response;

namespace WebApplication6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstructoresController : ControllerBase
    {
        private readonly AcademiaDbContext _context;

        public InstructoresController(AcademiaDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult RegistrarInstructor(InstructorRequest request)
        {
            try
            {
                var instructor = new Instructor
                {
                    Nombres = request.Nombres,
                    Especialidad = request.Especialidad,
                    Correo = request.Correo
                };

                _context.Instructores.Add(instructor);
                _context.SaveChanges();

                return Ok("Instructor registrado correctamente");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public IActionResult ObtenerTodos()
        {
            var response = _context.Instructores
                .Select(i => new InstructorResponse
                {
                    Nombres = i.Nombres,
                    Especialidad = i.Especialidad,
                    Correo = i.Correo
                })
                .ToList();

            return Ok(response);
        }

        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(int id)
        {
            var instructor = _context.Instructores
                .FirstOrDefault(i => i.InstructorId == id);

            if (instructor == null)
                return NotFound("Instructor no encontrado");

            return Ok(new InstructorResponse
            {
                Nombres = instructor.Nombres,
                Especialidad = instructor.Especialidad,
                Correo = instructor.Correo
            });
        }
    }
}