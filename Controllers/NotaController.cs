using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ApiNETSchool.Services;
using ApiNETSchool.Models;
using ApiNETSchool.DTOs;

namespace ApiNETSchool.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotaController : ControllerBase
    {
        private readonly INotumService _service;

        public NotaController(INotumService service)
        {

            _service = service;
        }

        [HttpGet]
        [Route("ListarNotas")]
        public async Task<IActionResult> ListarNotas()
        {
            var notas = await _service.AllNotas();
            return Ok(notas);
        }

        [HttpGet("ObtenerNota/{id}")]
        public async Task<ActionResult<Notum>> GetById(int id)
        {
            var nota = await _service.GetByIdAsync(id);

            if (nota == null)
                return NotFound();

            return Ok(nota);
        }

        [HttpPost]
        [Route("AgregarNota")]
        public async Task<IActionResult> AgregarNota(AddNotaDto notaDto)
        {
            try
            {
                var nota = await _service.AddNota(notaDto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = nota.Id },
                    nota);
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpPut("ModificarNota/{id}")]
        public async Task<IActionResult> ModificarNota(int id, UpdateNotaDto notaDto)
        {

            try
            {
                var actualizado = await _service.UpdateNota(id, notaDto);

                if (actualizado == 0)
                    return NotFound();
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpDelete("EliminarNota/{id}")]
        public async Task<IActionResult> EliminarNota(int id)
        {
            var eliminado = await _service.DeleteNota(id);
            if (eliminado == 0)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}

