using ApiNETSchool.Services;
using ApiNETSchool.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ApiNETSchool.DTOs;

namespace ApiNETSchool.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfesorController : ControllerBase
    {
        private readonly IProfesorService _service;

        public ProfesorController(IProfesorService profesorService)
        {

            _service = profesorService;
        }


        [HttpGet]
        [Route("ListarProfesores")]
        public async Task<ActionResult<List<ProfesorDto>>> ListarProfesores()
        {

            var profesores = await _service.GetAllAsync();

            return Ok(profesores);

        }

        [HttpGet("ObtenerProfesor/{id}")]
        public async Task<ActionResult<ProfesorDto>> GetById(int id)
        {
            var profesor = await _service.GetByIdAsync(id);

            if (profesor == null)
                return NotFound();

            return Ok(profesor);
        }


        [HttpPost]
        [Route("AgregarProfesor")]
        public async Task<ActionResult<ProfesorDto>> AgregarProfesor(AddProfesorDto profesorDto)
        {

            var profesorResponse = await _service.AddProfesor(profesorDto);

            return Ok(profesorResponse);

        }

        [HttpPut("ModificarProfesor/{id}")]
        public async Task<IActionResult> ModificarProfesor(int id, UpdateProfesorDto profesorDto)
        {
            var actualizado = await _service.UpdateProfesor(id, profesorDto);
            //Asumiendo que modelo.id se llena tras SaveChangesAsync()
            return Ok(actualizado);
        }

        [HttpDelete("EliminarProfesor/{id}")]
        public async Task<IActionResult> EliminarProfesor(int id)
        {

            var eliminado = await _service.DeleteProfesor(id);

            if (eliminado == 0)
            {
                return NotFound(new
                {
                    mensaje = "El profesor no existe."
                });
            }

            if (eliminado == -1)
            {
                return Conflict(new
                {
                    mensaje = "No se puede eliminar el profesor porque tiene notas asociadas."
                });
            }

            return NoContent();
        }
    }
}

