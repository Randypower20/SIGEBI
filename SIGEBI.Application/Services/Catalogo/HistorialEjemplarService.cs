using SIGEBI.Application.Base;
using SIGEBI.Application.Dtos.Catalogo;
using SIGEBI.Application.Interfaces.Catalogo;
using SIGEBI.Domain.Entities.Catalogo;
using SIGEBI.Persistence.Interfaces.Catalogo;
using SIGEBI.Persistence.Interfaces.Usuarios;

namespace SIGEBI.Application.Services.Catalogo
{
    public class HistorialEjemplarService : IHistorialEjemplarService
    {
        private readonly IHistorialEjemplarRepository _historialEjemplarRepository;
        private readonly IEjemplarRepository _ejemplarRepository;
        private readonly IUsuarioRepository _usuarioRepository;

        public HistorialEjemplarService(
            IHistorialEjemplarRepository historialEjemplarRepository,
            IEjemplarRepository ejemplarRepository,
            IUsuarioRepository usuarioRepository)
        {
            _historialEjemplarRepository = historialEjemplarRepository;
            _ejemplarRepository = ejemplarRepository;
            _usuarioRepository = usuarioRepository;
        }

        public async Task<OperationResult<List<HistorialEjemplarDto>>> GetAllAsync()
        {
            var historiales = await _historialEjemplarRepository.GetAllAsync();
            var usuarios = await _usuarioRepository.GetAllAsync();

            var result = historiales.Select(historial => new HistorialEjemplarDto
            {
                Id = historial.Id,
                EjemplarId = historial.EjemplarId,
                EstadoAnterior = historial.EstadoAnterior,
                EstadoNuevo = historial.EstadoNuevo,
                FechaHora = historial.FechaHora,
                UsuarioId = historial.UsuarioId,
                UsuarioNombre = historial.UsuarioId.HasValue
                    ? usuarios.FirstOrDefault(u => u.Id == historial.UsuarioId.Value)?.Nombre
                    : null
            }).ToList();

            return OperationResult<List<HistorialEjemplarDto>>.Ok(result, "Historiales de ejemplares obtenidos correctamente.");
        }

        public async Task<OperationResult<HistorialEjemplarDto>> GetByIdAsync(int id)
        {
            var historial = await _historialEjemplarRepository.GetEntityByIdAsync(id);

            if (historial is null)
            {
                return OperationResult<HistorialEjemplarDto>.Fail("El historial del ejemplar no existe.");
            }

            var usuario = historial.UsuarioId.HasValue
                ? await _usuarioRepository.GetEntityByIdAsync(historial.UsuarioId.Value)
                : null;

            var result = new HistorialEjemplarDto
            {
                Id = historial.Id,
                EjemplarId = historial.EjemplarId,
                EstadoAnterior = historial.EstadoAnterior,
                EstadoNuevo = historial.EstadoNuevo,
                FechaHora = historial.FechaHora,
                UsuarioId = historial.UsuarioId,
                UsuarioNombre = usuario?.Nombre
            };

            return OperationResult<HistorialEjemplarDto>.Ok(result, "Historial del ejemplar obtenido correctamente.");
        }

        public async Task<OperationResult<HistorialEjemplarDto>> SaveAsync(HistorialEjemplarDto dto)
        {
            var ejemplar = await _ejemplarRepository.GetEntityByIdAsync(dto.EjemplarId);

            if (ejemplar is null)
            {
                return OperationResult<HistorialEjemplarDto>.Fail("El ejemplar indicado no existe.");
            }

            if (dto.UsuarioId.HasValue)
            {
                var usuario = await _usuarioRepository.GetEntityByIdAsync(dto.UsuarioId.Value);

                if (usuario is null)
                {
                    return OperationResult<HistorialEjemplarDto>.Fail("El usuario indicado no existe.");
                }
            }

            var historial = new HistorialEjemplar
            {
                EjemplarId = dto.EjemplarId,
                EstadoAnterior = dto.EstadoAnterior,
                EstadoNuevo = dto.EstadoNuevo,
                FechaHora = dto.FechaHora == default ? DateTime.Now : dto.FechaHora,
                UsuarioId = dto.UsuarioId
            };

            await _historialEjemplarRepository.SaveEntityAsync(historial);

            var result = new HistorialEjemplarDto
            {
                Id = historial.Id,
                EjemplarId = historial.EjemplarId,
                EstadoAnterior = historial.EstadoAnterior,
                EstadoNuevo = historial.EstadoNuevo,
                FechaHora = historial.FechaHora,
                UsuarioId = historial.UsuarioId
            };

            return OperationResult<HistorialEjemplarDto>.Ok(result, "Historial del ejemplar registrado correctamente.");
        }

        public async Task<OperationResult<HistorialEjemplarDto>> UpdateAsync(HistorialEjemplarDto dto)
        {
            var historial = await _historialEjemplarRepository.GetEntityByIdAsync(dto.Id);

            if (historial is null)
            {
                return OperationResult<HistorialEjemplarDto>.Fail("El historial del ejemplar no existe.");
            }

            var ejemplar = await _ejemplarRepository.GetEntityByIdAsync(dto.EjemplarId);

            if (ejemplar is null)
            {
                return OperationResult<HistorialEjemplarDto>.Fail("El ejemplar indicado no existe.");
            }

            historial.EjemplarId = dto.EjemplarId;
            historial.EstadoAnterior = dto.EstadoAnterior;
            historial.EstadoNuevo = dto.EstadoNuevo;
            historial.FechaHora = dto.FechaHora;
            historial.UsuarioId = dto.UsuarioId;

            await _historialEjemplarRepository.UpdateEntityAsync(historial);

            var result = new HistorialEjemplarDto
            {
                Id = historial.Id,
                EjemplarId = historial.EjemplarId,
                EstadoAnterior = historial.EstadoAnterior,
                EstadoNuevo = historial.EstadoNuevo,
                FechaHora = historial.FechaHora,
                UsuarioId = historial.UsuarioId
            };

            return OperationResult<HistorialEjemplarDto>.Ok(result, "Historial del ejemplar actualizado correctamente.");
        }

        public async Task<OperationResult> RemoveAsync(int id)
        {
            var historial = await _historialEjemplarRepository.GetEntityByIdAsync(id);

            if (historial is null)
            {
                return OperationResult.Fail("El historial del ejemplar no existe.");
            }

            await _historialEjemplarRepository.RemoveEntityAsync(historial);

            return OperationResult.Ok("Historial del ejemplar eliminado correctamente.");

        }
    }
}
