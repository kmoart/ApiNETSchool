using ApiNETSchool.Services;
using ApiNETSchool.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ApiNETSchool.DTOs;

namespace ApiNETSchool.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstudianteController : ControllerBase
    {
        private readonly IEstudianteService _service;

        public EstudianteController(IEstudianteService estudianteService)
        {
            _service = estudianteService;
        }

        [HttpGet]
        [Route("ListarEstudiantes")]
        public async Task<ActionResult<List<EstudianteDto>>> GetAll()
        {
            var estudiantes = await _service.AllStudents();

            return Ok(estudiantes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EstudianteDto>> GetById([FromRoute] int id)
        {
            var estudiante = await _service.GetByIdAsync(id);

            if (estudiante == null)
                return NotFound();

            return Ok(estudiante);
        }

        [HttpPost]
        [Route("AgregarEstudiante")]
        public async Task<ActionResult<EstudianteDto>> AgregarEstudiante(AddEstudianteDto estudiante)
        {

            var estudianteResponse = await _service.AddStudent(estudiante);

            //Asumiendo que estudiante.id se llena tras SaveChangesAsync
            return Ok(estudianteResponse);
        }

        [HttpPut("ModificarEstudiante/{id}")]
        public async Task<IActionResult> ModificarEstudiante(
            int id, [FromBody] UpdateEstudianteDto estudiante)
        {

            var actualizado = await _service.UpdateStudent(id, estudiante);
            return Ok(actualizado);
        }

        [HttpDelete("EliminarEstudiante/{id}")]
        public async Task<IActionResult> EliminarEstudiante(int id)
        {
            var eliminado = await _service.DeleteStudent(id);
            if (eliminado == 0)
            {
                return NotFound(new
                {
                    mensaje = "El estudiante no existe."
                });
            }

            if (eliminado == -1)
            {
                return Conflict(new
                {
                    mensaje = "No se puede eliminar el estudiante porque tiene notas asociadas."
                });
            }

            return NoContent();
        }
    }


}

