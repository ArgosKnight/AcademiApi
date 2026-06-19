namespace WebApplication6.Response
{
    public class PagoResponse
    {
        public decimal Monto { get; set; }

        public DateTime FechaPago { get; set; }

        public string Estudiante { get; set; } = string.Empty;

        public string Curso { get; set; } = string.Empty;
    }
}