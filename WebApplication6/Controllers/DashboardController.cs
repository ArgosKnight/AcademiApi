using Microsoft.AspNetCore.Mvc;
using WebApplication6.Data;
using WebApplication6.Response;

namespace WebApplication6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly AcademiaDbContext _context;

        public DashboardController(AcademiaDbContext context)
        {
            _context = context;
        }

        [HttpGet("resumen")]
        public ActionResult<DashboardResponse> ObtenerResumen()
        {
            var response = new DashboardResponse
            {
                TotalEstudiantes = _context.Estudiantes.Count(),
                TotalInstructores = _context.Instructores.Count(),
                TotalCursos = _context.Cursos.Count(),
                TotalMatriculas = _context.Matriculas.Count(),
                TotalPagos = _context.Pagos.Count(),
                MontoTotalPagado = _context.Pagos.Sum(p => p.Monto)
            };

            return Ok(response);
        }
    }
}