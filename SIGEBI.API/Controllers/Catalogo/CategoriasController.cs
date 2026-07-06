using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Dtos.Catalogo;
using SIGEBI.Application.Interfaces.Catalogo;


namespace SIGEBI.API.Controllers.Catalogo
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriasController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet("GetCategorias")]
        public async Task<IActionResult> Get()
        {
            var result = await _categoriaService.GetAllAsync();

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpGet("GetCategoriaById")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _categoriaService.GetByIdAsync(id);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("CreateCategoria")]
        public async Task<IActionResult> Post([FromBody] CategoriaDto categoriaDto)
        {
            var result = await _categoriaService.SaveAsync(categoriaDto);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("ModifyCategoria")]
        public async Task<IActionResult> Put([FromBody] CategoriaDto categoriaDto)
        {
            var result = await _categoriaService.UpdateAsync(categoriaDto);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("DisableCategoria")]
        public async Task<IActionResult> DisableCategoria([FromBody] CategoriaDto categoriaDto)
        {
            var result = await _categoriaService.RemoveAsync(categoriaDto.Id);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }
    }
}
