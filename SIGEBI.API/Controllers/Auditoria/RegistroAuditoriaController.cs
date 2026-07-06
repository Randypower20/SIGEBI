using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Dtos.Auditoria;
using SIGEBI.Application.Interfaces.Auditoria;

namespace SIGEBI.API.Controllers.Auditoria
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistroAuditoriaController : ControllerBase
    {
        private readonly IRegistroAuditoriaService _registroAuditoriaService;

        public RegistroAuditoriaController(IRegistroAuditoriaService registroAuditoriaService)
        {
            _registroAuditoriaService = registroAuditoriaService;
        }

        [HttpGet("GetRegistrosAuditoria")]
        public async Task<IActionResult> Get()
        {
            var result = await _registroAuditoriaService.GetAllAsync();

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpGet("GetRegistroAuditoriaById")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _registroAuditoriaService.GetByIdAsync(id);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("CreateRegistroAuditoria")]
        public async Task<IActionResult> Post([FromBody] RegistroAuditoriaDto registroAuditoriaDto)
        {
            var result = await _registroAuditoriaService.RegistrarAsync(registroAuditoriaDto);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }
    }
}