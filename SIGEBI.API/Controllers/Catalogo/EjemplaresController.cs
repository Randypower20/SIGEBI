using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Dtos.Catalogo;
using SIGEBI.Application.Interfaces.Catalogo;

namespace SIGEBI.API.Controllers.Catalogo
{
    [Route("api/[controller]")]
    [ApiController]
    public class EjemplaresController : ControllerBase
    {
        private readonly IEjemplarService _ejemplarService;

        public EjemplaresController(IEjemplarService ejemplarService)
        {
            _ejemplarService = ejemplarService;
        }

        [HttpGet("GetEjemplares")]
        public async Task<IActionResult> Get()
        {
            var result = await _ejemplarService.GetAllAsync();

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpGet("GetEjemplarById")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _ejemplarService.GetByIdAsync(id);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("CreateEjemplar")]
        public async Task<IActionResult> Post([FromBody] EjemplarDto ejemplarDto)
        {
            var result = await _ejemplarService.SaveAsync(ejemplarDto);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("ModifyEjemplar")]
        public async Task<IActionResult> Put([FromBody] EjemplarDto ejemplarDto)
        {
            var result = await _ejemplarService.UpdateAsync(ejemplarDto);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("DisableEjemplar")]
        public async Task<IActionResult> DisableEjemplar([FromBody] EjemplarDto ejemplarDto)
        {
            var result = await _ejemplarService.RemoveAsync(ejemplarDto.Id);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }
    }
}