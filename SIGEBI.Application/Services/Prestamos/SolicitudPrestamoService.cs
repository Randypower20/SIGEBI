using SIGEBI.Application.Base;
using SIGEBI.Application.Dtos.Prestamos;
using SIGEBI.Application.Interfaces.Prestamos;
using SIGEBI.Domain.Entities.Prestamos;
using SIGEBI.Domain.Enums;
using SIGEBI.Persistence.Interfaces.Catalogo;
using SIGEBI.Persistence.Interfaces.Prestamos;
using SIGEBI.Persistence.Interfaces.Usuarios;

namespace SIGEBI.Application.Services.Prestamos
{
    public class SolicitudPrestamoService : ISolicitudPrestamoService
    {
        private readonly ISolicitudPrestamoRepository _solicitudPrestamoRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IRecursoBibliograficoRepository _recursoBibliograficoRepository;

        public SolicitudPrestamoService(
            ISolicitudPrestamoRepository solicitudPrestamoRepository,
            IUsuarioRepository usuarioRepository,
            IRecursoBibliograficoRepository recursoBibliograficoRepository)
        {
            _solicitudPrestamoRepository = solicitudPrestamoRepository;
            _usuarioRepository = usuarioRepository;
            _recursoBibliograficoRepository = recursoBibliograficoRepository;
        }

        public async Task<OperationResult<List<SolicitudPrestamoDto>>> GetAllAsync()
        {
            var solicitudes = await _solicitudPrestamoRepository.GetAllAsync();
            var usuarios = await _usuarioRepository.GetAllAsync();
            var recursos = await _recursoBibliograficoRepository.GetAllAsync();

            var result = solicitudes.Select(solicitud => new SolicitudPrestamoDto
            {
                Id = solicitud.Id,
                UsuarioId = solicitud.UsuarioId,
                UsuarioNombre = usuarios.FirstOrDefault(u => u.Id == solicitud.UsuarioId)?.Nombre,
                RecursoBibliograficoId = solicitud.RecursoBibliograficoId,
                TituloRecurso = recursos.FirstOrDefault(r => r.Id == solicitud.RecursoBibliograficoId)?.Titulo,
                FechaSolicitud = solicitud.FechaSolicitud,
                Estado = solicitud.Estado,
                MotivoRechazo = solicitud.MotivoRechazo
            }).ToList();

            return OperationResult<List<SolicitudPrestamoDto>>.Ok(result, "Solicitudes de préstamo obtenidas correctamente.");
        }

        public async Task<OperationResult<SolicitudPrestamoDto>> GetByIdAsync(int id)
        {
            var solicitud = await _solicitudPrestamoRepository.GetEntityByIdAsync(id);

            if (solicitud is null)
            {
                return OperationResult<SolicitudPrestamoDto>.Fail("La solicitud de préstamo no existe.");
            }

            var usuario = await _usuarioRepository.GetEntityByIdAsync(solicitud.UsuarioId);
            var recurso = await _recursoBibliograficoRepository.GetEntityByIdAsync(solicitud.RecursoBibliograficoId);

            var result = new SolicitudPrestamoDto
            {
                Id = solicitud.Id,
                UsuarioId = solicitud.UsuarioId,
                UsuarioNombre = usuario?.Nombre,
                RecursoBibliograficoId = solicitud.RecursoBibliograficoId,
                TituloRecurso = recurso?.Titulo,
                FechaSolicitud = solicitud.FechaSolicitud,
                Estado = solicitud.Estado,
                MotivoRechazo = solicitud.MotivoRechazo
            };

            return OperationResult<SolicitudPrestamoDto>.Ok(result, "Solicitud de préstamo obtenida correctamente.");
        }

        public async Task<OperationResult<SolicitudPrestamoDto>> SaveAsync(CrearSolicitudPrestamoDto dto)
        {
            var usuario = await _usuarioRepository.GetEntityByIdAsync(dto.UsuarioId);

            if (usuario is null)
            {
                return OperationResult<SolicitudPrestamoDto>.Fail("El usuario indicado no existe.");
            }

            if (usuario.Estado != EstadoUsuario.Activo)
            {
                return OperationResult<SolicitudPrestamoDto>.Fail("El usuario no está activo.");
            }

            var recurso = await _recursoBibliograficoRepository.GetEntityByIdAsync(dto.RecursoBibliograficoId);

            if (recurso is null)
            {
                return OperationResult<SolicitudPrestamoDto>.Fail("El recurso bibliográfico indicado no existe.");
            }

            var existeSolicitudPendiente = await _solicitudPrestamoRepository.ExistsAsync(x =>
                x.UsuarioId == dto.UsuarioId &&
                x.RecursoBibliograficoId == dto.RecursoBibliograficoId &&
                x.Estado == EstadoSolicitud.Pendiente);

            if (existeSolicitudPendiente)
            {
                return OperationResult<SolicitudPrestamoDto>.Fail("El usuario ya tiene una solicitud pendiente para este recurso.");
            }

            var solicitud = new SolicitudPrestamo
            {
                UsuarioId = dto.UsuarioId,
                RecursoBibliograficoId = dto.RecursoBibliograficoId,
                FechaSolicitud = DateTime.Now,
                Estado = EstadoSolicitud.Pendiente
            };

            await _solicitudPrestamoRepository.SaveEntityAsync(solicitud);

            var result = new SolicitudPrestamoDto
            {
                Id = solicitud.Id,
                UsuarioId = solicitud.UsuarioId,
                UsuarioNombre = usuario.Nombre,
                RecursoBibliograficoId = solicitud.RecursoBibliograficoId,
                TituloRecurso = recurso.Titulo,
                FechaSolicitud = solicitud.FechaSolicitud,
                Estado = solicitud.Estado,
                MotivoRechazo = solicitud.MotivoRechazo
            };

            return OperationResult<SolicitudPrestamoDto>.Ok(result, "Solicitud de préstamo registrada correctamente.");
        }

        public async Task<OperationResult<SolicitudPrestamoDto>> UpdateAsync(SolicitudPrestamoDto dto)
        {
            var solicitud = await _solicitudPrestamoRepository.GetEntityByIdAsync(dto.Id);

            if (solicitud is null)
            {
                return OperationResult<SolicitudPrestamoDto>.Fail("La solicitud de préstamo no existe.");
            }

            if (solicitud.Estado != EstadoSolicitud.Pendiente)
            {
                return OperationResult<SolicitudPrestamoDto>.Fail("Solo se puede decidir una solicitud pendiente.");
            }

            if (dto.Estado != EstadoSolicitud.Aprobada && dto.Estado != EstadoSolicitud.Rechazada)
            {
                return OperationResult<SolicitudPrestamoDto>.Fail("La solicitud debe aprobarse o rechazarse.");
            }

            var motivoRechazo = string.IsNullOrWhiteSpace(dto.MotivoRechazo)
                ? null
                : dto.MotivoRechazo.Trim();

            if (dto.Estado == EstadoSolicitud.Rechazada && motivoRechazo is null)
            {
                return OperationResult<SolicitudPrestamoDto>.Fail("Debe indicar el motivo de rechazo.");
            }

            if (motivoRechazo?.Length > 500)
            {
                return OperationResult<SolicitudPrestamoDto>.Fail("El motivo de rechazo no puede tener más de 500 caracteres.");
            }

            solicitud.Estado = dto.Estado;
            solicitud.MotivoRechazo = dto.Estado == EstadoSolicitud.Rechazada ? motivoRechazo : null;

            await _solicitudPrestamoRepository.UpdateEntityAsync(solicitud);

            var result = await GetByIdAsync(solicitud.Id);

            return OperationResult<SolicitudPrestamoDto>.Ok(
                result.Data!,
                "Solicitud de préstamo actualizada correctamente.");
        }

        public async Task<OperationResult> RemoveAsync(int id)
        {
            var solicitud = await _solicitudPrestamoRepository.GetEntityByIdAsync(id);

            if (solicitud is null)
            {
                return OperationResult.Fail("La solicitud de préstamo no existe.");
            }

            await _solicitudPrestamoRepository.RemoveEntityAsync(solicitud);

            return OperationResult.Ok("Solicitud de préstamo eliminada correctamente.");
        }
    }
}
