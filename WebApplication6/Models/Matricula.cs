using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication6.Models
{
    public class Matricula
    {
        [Key]
        public int MatriculaId { get; set; }

        public DateTime FechaMatricula { get; set; }

        [ForeignKey(nameof(Estudiante))]
        public int EstudianteId { get; set; }

        public Estudiante Estudiante { get; set; }

        [ForeignKey(nameof(Curso))]
        public int CursoId { get; set; }

        public Curso Curso { get; set; }

        public ICollection<Pago> Pagos { get; set; }
            = new List<Pago>();
    }
}