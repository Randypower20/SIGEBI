using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Dtos.Catalogo;
using SIGEBI.Application.Interfaces.Catalogo;

namespace SIGEBI.API.Controllers.Catalogo
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutoresController : ControllerBase
    {
        private readonly IAutorService _autorService;

        public AutoresController(IAutorService autorService)
        {
            _autorService = autorService;
        }

        [HttpGet("GetAutores")]
        public async Task<IActionResult> Get()
        {
            var result = await _autorService.GetAllAsync();

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpGet("GetAutorById")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _autorService.GetByIdAsync(id);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("CreateAutor")]
        public async Task<IActionResult> Post([FromBody] AutorDto autorDto)
        {
            var result = await _autorService.SaveAsync(autorDto);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("ModifyAutor")]
        public async Task<IActionResult> Put([FromBody] AutorDto autorDto)
        {
            var result = await _autorService.UpdateAsync(autorDto);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("DisableAutor")]
        public async Task<IActionResult> DisableAutor([FromBody] AutorDto autorDto)
        {
            var result = await _autorService.RemoveAsync(autorDto.Id);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }
    }
}