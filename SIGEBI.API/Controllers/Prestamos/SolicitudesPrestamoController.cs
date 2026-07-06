using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Dtos.Prestamos;
using SIGEBI.Application.Interfaces.Prestamos;

namespace SIGEBI.API.Controllers.Prestamos
{
    [Route("api/[controller]")]
    [ApiController]
    public class SolicitudesPrestamoController : ControllerBase
    {
        private readonly ISolicitudPrestamoService _solicitudPrestamoService;

        public SolicitudesPrestamoController(ISolicitudPrestamoService solicitudPrestamoService)
        {
            _solicitudPrestamoService = solicitudPrestamoService;
        }

        [HttpGet("GetSolicitudesPrestamo")]
        public async Task<IActionResult> Get()
        {
            var result = await _solicitudPrestamoService.GetAllAsync();

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpGet("GetSolicitudPrestamoById")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _solicitudPrestamoService.GetByIdAsync(id);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("CreateSolicitudPrestamo")]
        public async Task<IActionResult> Post([FromBody] CrearSolicitudPrestamoDto solicitudDto)
        {
            var result = await _solicitudPrestamoService.SaveAsync(solicitudDto);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("ModifySolicitudPrestamo")]
        public async Task<IActionResult> Put([FromBody] SolicitudPrestamoDto solicitudDto)
        {
            var result = await _solicitudPrestamoService.UpdateAsync(solicitudDto);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("DisableSolicitudPrestamo")]
        public async Task<IActionResult> DisableSolicitudPrestamo([FromBody] SolicitudPrestamoDto solicitudDto)
        {
            var result = await _solicitudPrestamoService.RemoveAsync(solicitudDto.Id);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }
    }
}