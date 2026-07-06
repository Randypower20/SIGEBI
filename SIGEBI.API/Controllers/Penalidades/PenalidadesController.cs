using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Dtos.Penalidades;
using SIGEBI.Application.Interfaces.Penalidades;

namespace SIGEBI.API.Controllers.Penalidades
{
    [Route("api/[controller]")]
    [ApiController]
    public class PenalidadesController : ControllerBase
    {
        private readonly IPenalidadService _penalidadService;

        public PenalidadesController(IPenalidadService penalidadService)
        {
            _penalidadService = penalidadService;
        }

        [HttpGet("GetPenalidades")]
        public async Task<IActionResult> Get()
        {
            var result = await _penalidadService.GetAllAsync();

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpGet("GetPenalidadById")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _penalidadService.GetByIdAsync(id);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("CreatePenalidad")]
        public async Task<IActionResult> Post([FromBody] CrearPenalidadDto penalidadDto)
        {
            var result = await _penalidadService.SaveAsync(penalidadDto);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("ModifyPenalidad")]
        public async Task<IActionResult> Put([FromBody] PenalidadDto penalidadDto)
        {
            var result = await _penalidadService.UpdateAsync(penalidadDto);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("DisablePenalidad")]
        public async Task<IActionResult> DisablePenalidad([FromBody] PenalidadDto penalidadDto)
        {
            var result = await _penalidadService.RemoveAsync(penalidadDto.Id);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }
    }
}