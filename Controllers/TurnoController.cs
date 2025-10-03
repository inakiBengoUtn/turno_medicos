using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TurnosConsultorioMedico.DTOs;
using TurnosConsultorioMedico.Services.Interfaces;

namespace TurnosConsultorioMedico.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TurnoController : ControllerBase
    {
        ITurnoService _service;
        public TurnoController(ITurnoService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Post(CreateTurnoDTO dto)
        {
            try
            {
                bool? result = await _service.CreateTurno(dto);
                if (result == null)
                    return Conflict("El turno solicitado ya se encuentra ocupado");
                
                if (result == false)
                    return BadRequest("No se pudo crear el turno");

                return Ok("Turno creado exitosamente");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet()]
        public async Task<IActionResult> GetCantidad(string? fecha, string? hora, int? matricula)
        {
            try
            {
                int result = await _service.GetCantidadTurno(fecha, hora, matricula);
                return Ok($"Se tiene {result} turnos");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
