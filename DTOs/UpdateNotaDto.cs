using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ApiNETSchool.DTOs
{
    public class UpdateNotaDto
    {
        public string Nombre { get; set; } = string.Empty;
        public int IdProfesor { get; set; }
        public int IdEstudiante { get; set; }
        public decimal Valor { get; set; }
    }
}
