using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication6.Models
{
    public class Curso
    {
        [Key]
        public int CursoId { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public decimal Precio { get; set; }

        [ForeignKey(nameof(Instructor))]
        public int InstructorId { get; set; }

        public Instructor Instructor { get; set; }

        public ICollection<Matricula> Matriculas { get; set; }
            = new List<Matricula>();
    }
}