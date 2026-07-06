using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Dtos.Catalogo;
using SIGEBI.Application.Interfaces.Catalogo;

namespace SIGEBI.API.Controllers.Catalogo
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecursosBibliograficosController : ControllerBase
    {
        private readonly IRecursoBibliograficoService _recursoBibliograficoService;

        public RecursosBibliograficosController(IRecursoBibliograficoService recursoBibliograficoService)
        {
            _recursoBibliograficoService = recursoBibliograficoService;
        }

        [HttpGet("GetRecursosBibliograficos")]
        public async Task<IActionResult> Get()
        {
            var result = await _recursoBibliograficoService.GetAllAsync();

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpGet("GetRecursoBibliograficoById")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _recursoBibliograficoService.GetByIdAsync(id);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("CreateRecursoBibliografico")]
        public async Task<IActionResult> Post([FromBody] CrearRecursoBibliograficoDto recursoDto)
        {
            var result = await _recursoBibliograficoService.SaveAsync(recursoDto);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("ModifyRecursoBibliografico")]
        public async Task<IActionResult> Put([FromBody] ActualizarRecursoBibliograficoDto recursoDto)
        {
            var result = await _recursoBibliograficoService.UpdateAsync(recursoDto);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("DisableRecursoBibliografico")]
        public async Task<IActionResult> DisableRecursoBibliografico([FromBody] RecursoBibliograficoDto recursoDto)
        {
            var result = await _recursoBibliograficoService.RemoveAsync(recursoDto.Id);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }
    }
}