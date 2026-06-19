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
    public class PagosController : ControllerBase
    {
        private readonly AcademiaDbContext _context;

        public PagosController(AcademiaDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult RegistrarPago(PagoRequest request)
        {
            var matricula = _context.Matriculas
                .FirstOrDefault(m => m.MatriculaId == request.MatriculaId);

            if (matricula == null)
                return BadRequest("Matrícula no existe");

            var pago = new Pago
            {
                MatriculaId = request.MatriculaId,
                Monto = request.Monto,
                FechaPago = DateTime.Now
            };

            _context.Pagos.Add(pago);
            _context.SaveChanges();

            return Ok("Pago registrado correctamente");
        }

        [HttpGet]
        public IActionResult ObtenerTodos()
        {
            var response = _context.Pagos
                .Include(p => p.Matricula)
                    .ThenInclude(m => m.Estudiante)
                .Include(p => p.Matricula)
                    .ThenInclude(m => m.Curso)
                .Select(p => new PagoResponse
                {
                    Monto = p.Monto,
                    FechaPago = p.FechaPago,
                    Estudiante = p.Matricula.Estudiante.Nombres,
                    Curso = p.Matricula.Curso.Nombre
                })
                .ToList();

            return Ok(response);
        }

        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(int id)
        {
            var pago = _context.Pagos
                .Include(p => p.Matricula)
                    .ThenInclude(m => m.Estudiante)
                .Include(p => p.Matricula)
                    .ThenInclude(m => m.Curso)
                .FirstOrDefault(p => p.PagoId == id);

            if (pago == null)
                return NotFound("Pago no encontrado");

            return Ok(new PagoResponse
            {
                Monto = pago.Monto,
                FechaPago = pago.FechaPago,
                Estudiante = pago.Matricula.Estudiante.Nombres,
                Curso = pago.Matricula.Curso.Nombre
            });
        }
    }
}