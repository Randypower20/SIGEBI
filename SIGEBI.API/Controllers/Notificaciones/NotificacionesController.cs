using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Dtos.Notificaciones;
using SIGEBI.Application.Interfaces.Notificaciones;

namespace SIGEBI.API.Controllers.Notificaciones
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificacionesController : ControllerBase
    {
        private readonly INotificacionService _notificacionService;

        public NotificacionesController(INotificacionService notificacionService)
        {
            _notificacionService = notificacionService;
        }

        [HttpGet("GetNotificaciones")]
        public async Task<IActionResult> Get()
        {
            var result = await _notificacionService.GetAllAsync();

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpGet("GetNotificacionById")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _notificacionService.GetByIdAsync(id);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("CreateNotificacion")]
        public async Task<IActionResult> Post([FromBody] NotificacionDto notificacionDto)
        {
            var result = await _notificacionService.SaveAsync(notificacionDto);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("ModifyNotificacion")]
        public async Task<IActionResult> Put([FromBody] NotificacionDto notificacionDto)
        {
            var result = await _notificacionService.UpdateAsync(notificacionDto);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("DisableNotificacion")]
        public async Task<IActionResult> DisableNotificacion([FromBody] NotificacionDto notificacionDto)
        {
            var result = await _notificacionService.RemoveAsync(notificacionDto.Id);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }
    }
}