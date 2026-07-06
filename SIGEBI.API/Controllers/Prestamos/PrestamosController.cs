using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Dtos.Prestamos;
using SIGEBI.Application.Interfaces.Prestamos;

namespace SIGEBI.API.Controllers.Prestamos
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrestamosController : ControllerBase
    {
        private readonly IPrestamoService _prestamoService;

        public PrestamosController(IPrestamoService prestamoService)
        {
            _prestamoService = prestamoService;
        }

        [HttpGet("GetPrestamos")]
        public async Task<IActionResult> Get()
        {
            var result = await _prestamoService.GetAllAsync();

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpGet("GetPrestamoById")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _prestamoService.GetByIdAsync(id);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("CreatePrestamo")]
        public async Task<IActionResult> Post([FromBody] RegistrarPrestamoDto prestamoDto)
        {
            var result = await _prestamoService.SaveAsync(prestamoDto);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("ModifyPrestamo")]
        public async Task<IActionResult> Put([FromBody] PrestamoDto prestamoDto)
        {
            var result = await _prestamoService.UpdateAsync(prestamoDto);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("DisablePrestamo")]
        public async Task<IActionResult> DisablePrestamo([FromBody] PrestamoDto prestamoDto)
        {
            var result = await _prestamoService.RemoveAsync(prestamoDto.Id);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }
    }
}