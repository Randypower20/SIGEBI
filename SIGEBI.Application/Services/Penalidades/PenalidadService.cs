using SIGEBI.Application.Base;
using SIGEBI.Application.Dtos.Penalidades;
using SIGEBI.Application.Interfaces.Penalidades;
using SIGEBI.Domain.Entities.Penalidades;
using SIGEBI.Domain.Enums;
using SIGEBI.Persistence.Interfaces.Penalidades;
using SIGEBI.Persistence.Interfaces.Prestamos;
using SIGEBI.Persistence.Interfaces.Usuarios;

namespace SIGEBI.Application.Services.Penalidades
{
    public class PenalidadService : IPenalidadService
    {
        private readonly IPenalidadRepository _penalidadRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IPrestamoRepository _prestamoRepository;

        public PenalidadService(
            IPenalidadRepository penalidadRepository,
            IUsuarioRepository usuarioRepository,
            IPrestamoRepository prestamoRepository)
        {
            _penalidadRepository = penalidadRepository;
            _usuarioRepository = usuarioRepository;
            _prestamoRepository = prestamoRepository;
        }

        public async Task<OperationResult<List<PenalidadDto>>> GetAllAsync()
        {
            var penalidades = await _penalidadRepository.GetAllAsync();
            var usuarios = await _usuarioRepository.GetAllAsync();

            var result = penalidades.Select(penalidad => new PenalidadDto
            {
                Id = penalidad.Id,
                UsuarioId = penalidad.UsuarioId,
                UsuarioNombre = usuarios.FirstOrDefault(u => u.Id == penalidad.UsuarioId)?.Nombre,
                PrestamoId = penalidad.PrestamoId,
                Motivo = penalidad.Motivo,
                FechaInicio = penalidad.FechaInicio,
                FechaResolucion = penalidad.FechaResolucion,
                MotivoResolucion = penalidad.MotivoResolucion,
                UsuarioResolucionId = penalidad.UsuarioResolucionId,
                Estado = penalidad.Estado
            }).ToList();

            return OperationResult<List<PenalidadDto>>.Ok(result, "Penalidades obtenidas correctamente.");
        }

        public async Task<OperationResult<PenalidadDto>> GetByIdAsync(int id)
        {
            var penalidad = await _penalidadRepository.GetEntityByIdAsync(id);

            if (penalidad is null)
            {
                return OperationResult<PenalidadDto>.Fail("La penalidad no existe.");
            }

            var usuario = await _usuarioRepository.GetEntityByIdAsync(penalidad.UsuarioId);

            var result = new PenalidadDto
            {
                Id = penalidad.Id,
                UsuarioId = penalidad.UsuarioId,
                UsuarioNombre = usuario?.Nombre,
                PrestamoId = penalidad.PrestamoId,
                Motivo = penalidad.Motivo,
                FechaInicio = penalidad.FechaInicio,
                FechaResolucion = penalidad.FechaResolucion,
                MotivoResolucion = penalidad.MotivoResolucion,
                UsuarioResolucionId = penalidad.UsuarioResolucionId,
                Estado = penalidad.Estado
            };

            return OperationResult<PenalidadDto>.Ok(result, "Penalidad obtenida correctamente.");
        }

        public async Task<OperationResult<PenalidadDto>> SaveAsync(CrearPenalidadDto dto)
        {
            var usuario = await _usuarioRepository.GetEntityByIdAsync(dto.UsuarioId);

            if (usuario is null)
            {
                return OperationResult<PenalidadDto>.Fail("El usuario indicado no existe.");
            }

            var prestamo = await _prestamoRepository.GetEntityByIdAsync(dto.PrestamoId);

            if (prestamo is null)
            {
                return OperationResult<PenalidadDto>.Fail("El préstamo indicado no existe.");
            }

            if (prestamo.UsuarioId != dto.UsuarioId)
            {
                return OperationResult<PenalidadDto>.Fail("El préstamo no pertenece al usuario indicado.");
            }

            if (string.IsNullOrWhiteSpace(dto.Motivo))
            {
                return OperationResult<PenalidadDto>.Fail("El motivo de la penalidad es obligatorio.");
            }

            var motivo = dto.Motivo.Trim();

            if (motivo.Length > 500)
            {
                return OperationResult<PenalidadDto>.Fail("El motivo de la penalidad no puede tener más de 500 caracteres.");
            }

            var existePenalidadActiva = await _penalidadRepository.ExistsAsync(x =>
                x.UsuarioId == dto.UsuarioId &&
                x.PrestamoId == dto.PrestamoId &&
                x.Estado == EstadoPenalizacion.Activa);

            if (existePenalidadActiva)
            {
                return OperationResult<PenalidadDto>.Fail("Ya existe una penalidad activa para este préstamo.");
            }

            var penalidad = new Penalidad
            {
                UsuarioId = dto.UsuarioId,
                PrestamoId = dto.PrestamoId,
                Motivo = motivo,
                FechaInicio = DateTime.Now,
                Estado = EstadoPenalizacion.Activa
            };

            await _penalidadRepository.SaveEntityAsync(penalidad);

            var result = new PenalidadDto
            {
                Id = penalidad.Id,
                UsuarioId = penalidad.UsuarioId,
                UsuarioNombre = usuario.Nombre,
                PrestamoId = penalidad.PrestamoId,
                Motivo = penalidad.Motivo,
                FechaInicio = penalidad.FechaInicio,
                FechaResolucion = penalidad.FechaResolucion,
                MotivoResolucion = penalidad.MotivoResolucion,
                UsuarioResolucionId = penalidad.UsuarioResolucionId,
                Estado = penalidad.Estado
            };

            return OperationResult<PenalidadDto>.Ok(result, "Penalidad registrada correctamente.");
        }

        public async Task<OperationResult<PenalidadDto>> UpdateAsync(PenalidadDto dto)
        {
            var penalidad = await _penalidadRepository.GetEntityByIdAsync(dto.Id);

            if (penalidad is null)
            {
                return OperationResult<PenalidadDto>.Fail("La penalidad no existe.");
            }

            if (string.IsNullOrWhiteSpace(dto.Motivo))
            {
                return OperationResult<PenalidadDto>.Fail("El motivo de la penalidad es obligatorio.");
            }

            if (!Enum.IsDefined(dto.Estado))
            {
                return OperationResult<PenalidadDto>.Fail("El estado de la penalidad no es válido.");
            }

            var motivo = dto.Motivo.Trim();
            var motivoResolucion = string.IsNullOrWhiteSpace(dto.MotivoResolucion)
                ? null
                : dto.MotivoResolucion.Trim();

            if (motivo.Length > 500 || motivoResolucion?.Length > 500)
            {
                return OperationResult<PenalidadDto>.Fail("Los motivos de penalidad no pueden tener más de 500 caracteres.");
            }

            if (dto.Estado == EstadoPenalizacion.Resuelta && motivoResolucion is null)
            {
                return OperationResult<PenalidadDto>.Fail("Debe indicar el motivo de resolución de la penalidad.");
            }

            if (dto.UsuarioResolucionId.HasValue)
            {
                var usuarioResolucion = await _usuarioRepository.GetEntityByIdAsync(dto.UsuarioResolucionId.Value);

                if (usuarioResolucion is null)
                {
                    return OperationResult<PenalidadDto>.Fail("El usuario de resolución indicado no existe.");
                }
            }

            penalidad.Motivo = motivo;
            penalidad.MotivoResolucion = motivoResolucion;
            penalidad.UsuarioResolucionId = dto.UsuarioResolucionId;
            penalidad.Estado = dto.Estado;

            if (dto.Estado == EstadoPenalizacion.Resuelta && penalidad.FechaResolucion is null)
            {
                penalidad.FechaResolucion = DateTime.Now;
            }

            await _penalidadRepository.UpdateEntityAsync(penalidad);

            var result = await GetByIdAsync(penalidad.Id);

            return OperationResult<PenalidadDto>.Ok(result.Data!, "Penalidad actualizada correctamente.");
        }

        public async Task<OperationResult> RemoveAsync(int id)
        {
            var penalidad = await _penalidadRepository.GetEntityByIdAsync(id);

            if (penalidad is null)
            {
                return OperationResult.Fail("La penalidad no existe.");
            }

            await _penalidadRepository.RemoveEntityAsync(penalidad);

            return OperationResult.Ok("Penalidad eliminada correctamente.");

        }
    }
}
