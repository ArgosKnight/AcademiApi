namespace WebApplication6.Request
{
    public class CursoRequest
    {
        public string Nombre { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public decimal Precio { get; set; }

        public int InstructorId { get; set; }
    }
}