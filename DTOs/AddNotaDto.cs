namespace ApiNETSchool.DTOs
{
    public class AddNotaDto
    {
        public string Nombre { get; set; } = null!;
        public int IdProfesor { get; set; }
        public int IdEstudiante { get; set; }
        public decimal Valor { get; set; }
    }
}
