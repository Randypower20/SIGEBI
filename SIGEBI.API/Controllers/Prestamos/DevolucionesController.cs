using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Dtos.Prestamos;
using SIGEBI.Application.Interfaces.Prestamos;

namespace SIGEBI.API.Controllers.Prestamos
{
    [Route("api/[controller]")]
    [ApiController]
    public class DevolucionesController : ControllerBase
    {
        private readonly IDevolucionService _devolucionService;

        public DevolucionesController(IDevolucionService devolucionService)
        {
            _devolucionService = devolucionService;
        }

        [HttpPost("RegistrarDevolucion")]
        public async Task<IActionResult> RegistrarDevolucion([FromBody] RegistrarDevolucionDto dto)
        {
            var result = await _devolucionService.RegistrarDevolucionAsync(dto);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

    }
}
