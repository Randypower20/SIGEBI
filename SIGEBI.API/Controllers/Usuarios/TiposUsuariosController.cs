using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Dtos.Usuarios;
using SIGEBI.Application.Interfaces.Usuarios;


namespace SIGEBI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TiposUsuarioController : ControllerBase
    {
        private readonly ITipoUsuarioService _tipoUsuarioService;

        public TiposUsuarioController(ITipoUsuarioService tipoUsuarioService)
        {
            _tipoUsuarioService = tipoUsuarioService;
        }

        [HttpGet("GetTiposUsuario")]
        public async Task<IActionResult> Get()
        {
            var result = await _tipoUsuarioService.GetAllAsync();

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpGet("GetTipoUsuarioById")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _tipoUsuarioService.GetByIdAsync(id);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("CreateTipoUsuario")]
        public async Task<IActionResult> Post([FromBody] TipoUsuarioDto tipoUsuarioDto)
        {
            var result = await _tipoUsuarioService.SaveAsync(tipoUsuarioDto);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("ModifyTipoUsuario")]
        public async Task<IActionResult> Put([FromBody] TipoUsuarioDto tipoUsuarioDto)
        {
            var result = await _tipoUsuarioService.UpdateAsync(tipoUsuarioDto);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("DisableTipoUsuario")]
        public async Task<IActionResult> DisableTipoUsuario([FromBody] TipoUsuarioDto tipoUsuarioDto)
        {
            var result = await _tipoUsuarioService.RemoveAsync(tipoUsuarioDto.Id);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }
    }
}