using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication6.Models
{
    public class Pago
    {
        [Key]
        public int PagoId { get; set; }

        public decimal Monto { get; set; }

        public DateTime FechaPago { get; set; }

        [ForeignKey(nameof(Matricula))]
        public int MatriculaId { get; set; }

        public Matricula Matricula { get; set; }
    }
}