using SIGEBI.Application.Base;
using SIGEBI.Application.Dtos.Notificaciones;
using SIGEBI.Application.Interfaces.Notificaciones;
using SIGEBI.Domain.Entities.Notificaciones;
using SIGEBI.Domain.Enums;
using SIGEBI.Persistence.Interfaces.Notificaciones;
using SIGEBI.Persistence.Interfaces.Usuarios;

namespace SIGEBI.Application.Services.Notificaciones
{
    public class NotificacionService : INotificacionService
    {
        private readonly INotificacionRepository _notificacionRepository;
        private readonly IUsuarioRepository _usuarioRepository;

        public NotificacionService(
            INotificacionRepository notificacionRepository,
            IUsuarioRepository usuarioRepository)
        {
            _notificacionRepository = notificacionRepository;
            _usuarioRepository = usuarioRepository;
        }

        public async Task<OperationResult<List<NotificacionDto>>> GetAllAsync()
        {
            var notificaciones = await _notificacionRepository.GetAllAsync();
            var usuarios = await _usuarioRepository.GetAllAsync();

            var result = notificaciones.Select(notificacion => new NotificacionDto
            {
                Id = notificacion.Id,
                UsuarioId = notificacion.UsuarioId,
                UsuarioNombre = usuarios.FirstOrDefault(u => u.Id == notificacion.UsuarioId)?.Nombre,
                TipoEvento = notificacion.TipoEvento,
                Mensaje = notificacion.Mensaje,
                FechaEnvio = notificacion.FechaEnvio,
                Leida = notificacion.Leida
            }).ToList();

            return OperationResult<List<NotificacionDto>>.Ok(result, "Notificaciones obtenidas correctamente.");
        }

        public async Task<OperationResult<NotificacionDto>> GetByIdAsync(int id)
        {
            var notificacion = await _notificacionRepository.GetEntityByIdAsync(id);

            if (notificacion is null)
            {
                return OperationResult<NotificacionDto>.Fail("La notificación no existe.");
            }

            var usuario = await _usuarioRepository.GetEntityByIdAsync(notificacion.UsuarioId);

            var result = new NotificacionDto
            {
                Id = notificacion.Id,
                UsuarioId = notificacion.UsuarioId,
                UsuarioNombre = usuario?.Nombre,
                TipoEvento = notificacion.TipoEvento,
                Mensaje = notificacion.Mensaje,
                FechaEnvio = notificacion.FechaEnvio,
                Leida = notificacion.Leida
            };

            return OperationResult<NotificacionDto>.Ok(result, "Notificación obtenida correctamente.");
        }

        public async Task<OperationResult<NotificacionDto>> SaveAsync(NotificacionDto dto)
        {
            var usuario = await _usuarioRepository.GetEntityByIdAsync(dto.UsuarioId);

            if (usuario is null)
            {
                return OperationResult<NotificacionDto>.Fail("El usuario indicado no existe.");
            }

            if (string.IsNullOrWhiteSpace(dto.Mensaje))
            {
                return OperationResult<NotificacionDto>.Fail("El mensaje de la notificación es obligatorio.");
            }

            var notificacion = new Notificacion
            {
                UsuarioId = dto.UsuarioId,
                TipoEvento = dto.TipoEvento == 0 ? TipoEventoNotificacion.MensajeAdministrativo : dto.TipoEvento,
                Mensaje = dto.Mensaje,
                FechaEnvio = dto.FechaEnvio == default ? DateTime.Now : dto.FechaEnvio,
                Leida = dto.Leida
            };

            await _notificacionRepository.SaveEntityAsync(notificacion);

            var result = new NotificacionDto
            {
                Id = notificacion.Id,
                UsuarioId = notificacion.UsuarioId,
                UsuarioNombre = usuario.Nombre,
                TipoEvento = notificacion.TipoEvento,
                Mensaje = notificacion.Mensaje,
                FechaEnvio = notificacion.FechaEnvio,
                Leida = notificacion.Leida
            };

            return OperationResult<NotificacionDto>.Ok(result, "Notificación registrada correctamente.");
        }

        public async Task<OperationResult<NotificacionDto>> UpdateAsync(NotificacionDto dto)
        {
            var notificacion = await _notificacionRepository.GetEntityByIdAsync(dto.Id);

            if (notificacion is null)
            {
                return OperationResult<NotificacionDto>.Fail("La notificación no existe.");
            }

            var usuario = await _usuarioRepository.GetEntityByIdAsync(dto.UsuarioId);

            if (usuario is null)
            {
                return OperationResult<NotificacionDto>.Fail("El usuario indicado no existe.");
            }

            if (string.IsNullOrWhiteSpace(dto.Mensaje))
            {
                return OperationResult<NotificacionDto>.Fail("El mensaje de la notificación es obligatorio.");
            }

            notificacion.UsuarioId = dto.UsuarioId;
            notificacion.TipoEvento = dto.TipoEvento;
            notificacion.Mensaje = dto.Mensaje;
            notificacion.FechaEnvio = dto.FechaEnvio;
            notificacion.Leida = dto.Leida;

            await _notificacionRepository.UpdateEntityAsync(notificacion);

            var result = new NotificacionDto
            {
                Id = notificacion.Id,
                UsuarioId = notificacion.UsuarioId,
                UsuarioNombre = usuario.Nombre,
                TipoEvento = notificacion.TipoEvento,
                Mensaje = notificacion.Mensaje,
                FechaEnvio = notificacion.FechaEnvio,
                Leida = notificacion.Leida
            };

            return OperationResult<NotificacionDto>.Ok(result, "Notificación actualizada correctamente.");
        }

        public async Task<OperationResult> RemoveAsync(int id)
        {
            var notificacion = await _notificacionRepository.GetEntityByIdAsync(id);

            if (notificacion is null)
            {
                return OperationResult.Fail("La notificación no existe.");
            }

            await _notificacionRepository.RemoveEntityAsync(notificacion);

            return OperationResult.Ok("Notificación eliminada correctamente.");
        }
    }
}