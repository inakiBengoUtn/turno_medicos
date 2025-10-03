using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TurnosConsultorioMedico.Services.Interfaces;

namespace TurnosConsultorioMedico.Controllers
{
    [Route("api/medico/[controller]")]
    [ApiController]
    public class MedicoController : ControllerBase
    {
        IMedicoService _service; 

        public MedicoController(IMedicoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                var result = await _service.GetAllMedicos();
                if (result.Count <= 0)
                {
                    return NotFound();
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
