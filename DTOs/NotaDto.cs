//using ApiNETSchool.Models;

namespace ApiNETSchool.DTOs
{
    public class NotaDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public decimal Valor { get; set; }
        public int IdProfesor { get; set; }
        public string Profesor { get; set; } = null;
        public int IdEstudiante { get; set; }
        public string Estudiante { get; set; } = null!;
    }

    
}
