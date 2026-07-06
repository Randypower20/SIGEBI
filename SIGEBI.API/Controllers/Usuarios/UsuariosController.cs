using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Dtos.Usuarios;
using SIGEBI.Application.Interfaces.Usuarios;


namespace SIGEBI.API.Controllers.Usuarios
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {

        [Route("api/[controller]")]
        [ApiController]
        public class UsuariosController : ControllerBase
        {
            private readonly IUsuarioService _usuarioService;

            public UsuariosController(IUsuarioService usuarioService)
            {
                _usuarioService = usuarioService;
            }

            [HttpGet("GetUsuarios")]
            public async Task<IActionResult> Get()
            {
                var result = await _usuarioService.GetAllAsync();

                if (result.Success)
                    return Ok(result);

                return BadRequest(result);
            }

            [HttpGet("GetUsuarioById")]
            public async Task<IActionResult> Get(int id)
            {
                var result = await _usuarioService.GetByIdAsync(id);

                if (result.Success)
                    return Ok(result);

                return BadRequest(result);
            }

            [HttpPost("CreateUsuario")]
            public async Task<IActionResult> Post([FromBody] CrearUsuarioDto usuarioDto)
            {
                var result = await _usuarioService.SaveAsync(usuarioDto);

                if (result.Success)
                    return Ok(result);

                return BadRequest(result);
            }

            [HttpPost("ModifyUsuario")]
            public async Task<IActionResult> Put([FromBody] ActualizarUsuarioDto usuarioDto)
            {
                var result = await _usuarioService.UpdateAsync(usuarioDto);

                if (result.Success)
                    return Ok(result);

                return BadRequest(result);
            }

            [HttpPost("DisableUsuario")]
            public async Task<IActionResult> DisableUsuario([FromBody] UsuarioDto usuarioDto)
            {
                var result = await _usuarioService.RemoveAsync(usuarioDto.Id);

                if (result.Success)
                    return Ok(result);

                return BadRequest(result);
            }

        }
    }
}
