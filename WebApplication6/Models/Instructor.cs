using System.ComponentModel.DataAnnotations;

namespace WebApplication6.Models
{
    public class Instructor
    {
        [Key]
        public int InstructorId { get; set; }

        public string Nombres { get; set; } = string.Empty;

        public string Especialidad { get; set; } = string.Empty;

        public string Correo { get; set; } = string.Empty;

        public ICollection<Curso> Cursos { get; set; }
            = new List<Curso>();
    }
}