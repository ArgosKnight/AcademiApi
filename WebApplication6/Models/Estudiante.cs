using System.ComponentModel.DataAnnotations;

namespace WebApplication6.Models
{
    public class Estudiante
    {
        [Key]
        public int EstudianteId { get; set; }

        public string Nombres { get; set; } = string.Empty;

        public string Apellidos { get; set; } = string.Empty;

        public string Correo { get; set; } = string.Empty;

        public string Telefono { get; set; } = string.Empty;

        public ICollection<Matricula> Matriculas { get; set; }
            = new List<Matricula>();
    }
}