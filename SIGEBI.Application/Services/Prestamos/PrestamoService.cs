using SIGEBI.Application.Base;
using SIGEBI.Application.Dtos.Prestamos;
using SIGEBI.Application.Interfaces.Prestamos;
using SIGEBI.Domain.Entities.Catalogo;
using SIGEBI.Domain.Entities.Prestamos;
using SIGEBI.Domain.Entities.Usuarios;
using SIGEBI.Domain.Enums;
using SIGEBI.Persistence.Interfaces.Catalogo;
using SIGEBI.Persistence.Interfaces.Prestamos;
using SIGEBI.Persistence.Interfaces.Usuarios;

namespace SIGEBI.Application.Services.Prestamos
{
    public class PrestamoService : IPrestamoService
    {
        private readonly IPrestamoRepository _prestamoRepository;
        private readonly ISolicitudPrestamoRepository _solicitudPrestamoRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IEjemplarRepository _ejemplarRepository;
        private readonly IRecursoBibliograficoRepository _recursoBibliograficoRepository;
        private readonly IHistorialEjemplarRepository _historialEjemplarRepository;

        public PrestamoService(
            IPrestamoRepository prestamoRepository,
            ISolicitudPrestamoRepository solicitudPrestamoRepository,
            IUsuarioRepository usuarioRepository,
            IEjemplarRepository ejemplarRepository,
            IRecursoBibliograficoRepository recursoBibliograficoRepository,
            IHistorialEjemplarRepository historialEjemplarRepository)
        {
            _prestamoRepository = prestamoRepository;
            _solicitudPrestamoRepository = solicitudPrestamoRepository;
            _usuarioRepository = usuarioRepository;
            _ejemplarRepository = ejemplarRepository;
            _recursoBibliograficoRepository = recursoBibliograficoRepository;
            _historialEjemplarRepository = historialEjemplarRepository;
        }

        public async Task<OperationResult<List<PrestamoDto>>> GetAllAsync()
        {
            var prestamos = await _prestamoRepository.GetAllAsync();
            var usuarios = await _usuarioRepository.GetAllAsync();
            var ejemplares = await _ejemplarRepository.GetAllAsync();
            var recursos = await _recursoBibliograficoRepository.GetAllAsync();

            var result = prestamos.Select(prestamo =>
            {
                var ejemplar = ejemplares.FirstOrDefault(e => e.Id == prestamo.EjemplarId);
                var recurso = ejemplar is null
                    ? null
                    : recursos.FirstOrDefault(r => r.Id == ejemplar.RecursoBibliograficoId);
                var usuario = usuarios.FirstOrDefault(u => u.Id == prestamo.UsuarioId);

                return new PrestamoDto
                {
                    Id = prestamo.Id,
                    SolicitudPrestamoId = prestamo.SolicitudPrestamoId,
                    UsuarioId = prestamo.UsuarioId,
                    UsuarioNombre = ObtenerNombreCompleto(usuario),
                    EjemplarId = prestamo.EjemplarId,
                    TituloRecurso = recurso?.Titulo,
                    FechaPrestamo = prestamo.FechaPrestamo,
                    FechaLimite = prestamo.FechaLimite,
                    FechaDevolucion = prestamo.FechaDevolucion,
                    ObservacionDevolucion = prestamo.ObservacionDevolucion,
                    Estado = prestamo.Estado
                };
            }).ToList();

            return OperationResult<List<PrestamoDto>>.Ok(result, "Préstamos obtenidos correctamente.");
        }

        public async Task<OperationResult<PrestamoDto>> GetByIdAsync(int id)
        {
            var prestamo = await _prestamoRepository.GetEntityByIdAsync(id);

            if (prestamo is null)
            {
                return OperationResult<PrestamoDto>.Fail("El préstamo no existe.");
            }

            var usuario = await _usuarioRepository.GetEntityByIdAsync(prestamo.UsuarioId);
            var ejemplar = await _ejemplarRepository.GetEntityByIdAsync(prestamo.EjemplarId);

            string? tituloRecurso = null;

            if (ejemplar is not null)
            {
                var recurso = await _recursoBibliograficoRepository.GetEntityByIdAsync(ejemplar.RecursoBibliograficoId);
                tituloRecurso = recurso?.Titulo;
            }

            var result = new PrestamoDto
            {
                Id = prestamo.Id,
                SolicitudPrestamoId = prestamo.SolicitudPrestamoId,
                UsuarioId = prestamo.UsuarioId,
                UsuarioNombre = ObtenerNombreCompleto(usuario),
                EjemplarId = prestamo.EjemplarId,
                TituloRecurso = tituloRecurso,
                FechaPrestamo = prestamo.FechaPrestamo,
                FechaLimite = prestamo.FechaLimite,
                FechaDevolucion = prestamo.FechaDevolucion,
                ObservacionDevolucion = prestamo.ObservacionDevolucion,
                Estado = prestamo.Estado
            };

            return OperationResult<PrestamoDto>.Ok(result, "Préstamo obtenido correctamente.");
        }

        public async Task<OperationResult<PrestamoDto>> SaveAsync(RegistrarPrestamoDto dto)
        {
            var usuario = await _usuarioRepository.GetEntityByIdAsync(dto.UsuarioId);

            if (usuario is null)
            {
                return OperationResult<PrestamoDto>.Fail("El usuario indicado no existe.");
            }

            if (usuario.Estado != EstadoUsuario.Activo)
            {
                return OperationResult<PrestamoDto>.Fail("El usuario no está activo.");
            }

            var ejemplar = await _ejemplarRepository.GetEntityByIdAsync(dto.EjemplarId);

            if (ejemplar is null)
            {
                return OperationResult<PrestamoDto>.Fail("El ejemplar indicado no existe.");
            }

            if (ejemplar.Estado != EstadoEjemplar.Disponible)
            {
                return OperationResult<PrestamoDto>.Fail("El ejemplar no está disponible para préstamo.");
            }

            if (dto.FechaLimite <= DateTime.Now)
            {
                return OperationResult<PrestamoDto>.Fail("La fecha límite debe ser mayor que la fecha actual.");
            }

            if (dto.SolicitudPrestamoId.HasValue)
            {
                var solicitud = await _solicitudPrestamoRepository.GetEntityByIdAsync(dto.SolicitudPrestamoId.Value);

                if (solicitud is null)
                {
                    return OperationResult<PrestamoDto>.Fail("La solicitud de préstamo indicada no existe.");
                }

                if (solicitud.Estado != EstadoSolicitud.Aprobada)
                {
                    return OperationResult<PrestamoDto>.Fail("La solicitud de préstamo debe estar aprobada.");
                }

                if (solicitud.UsuarioId != dto.UsuarioId)
                {
                    return OperationResult<PrestamoDto>.Fail("La solicitud no pertenece al usuario indicado.");
                }

                if (solicitud.RecursoBibliograficoId != ejemplar.RecursoBibliograficoId)
                {
                    return OperationResult<PrestamoDto>.Fail("El ejemplar no pertenece al recurso solicitado.");
                }
            }

            var prestamosActivos = await _prestamoRepository.GetAllAsync();

            var usuarioTieneEseEjemplarPrestado = prestamosActivos.Any(p =>
                p.UsuarioId == dto.UsuarioId &&
                p.EjemplarId == dto.EjemplarId &&
                p.Estado == EstadoPrestamo.Activo);

            if (usuarioTieneEseEjemplarPrestado)
            {
                return OperationResult<PrestamoDto>.Fail("El usuario ya tiene este ejemplar en préstamo.");
            }

            var estadoAnterior = ejemplar.Estado;

            var prestamo = new Prestamo
            {
                SolicitudPrestamoId = dto.SolicitudPrestamoId,
                UsuarioId = dto.UsuarioId,
                EjemplarId = dto.EjemplarId,
                FechaPrestamo = DateTime.Now,
                FechaLimite = dto.FechaLimite,
                Estado = EstadoPrestamo.Activo
            };

            await _prestamoRepository.SaveEntityAsync(prestamo);

            ejemplar.Estado = EstadoEjemplar.Prestado;
            await _ejemplarRepository.UpdateEntityAsync(ejemplar);

            await _historialEjemplarRepository.SaveEntityAsync(new HistorialEjemplar
            {
                EjemplarId = ejemplar.Id,
                EstadoAnterior = estadoAnterior,
                EstadoNuevo = EstadoEjemplar.Prestado,
                FechaHora = DateTime.Now,
                UsuarioId = usuario.Id
            });

            var recurso = await _recursoBibliograficoRepository.GetEntityByIdAsync(ejemplar.RecursoBibliograficoId);

            var result = new PrestamoDto
            {
                Id = prestamo.Id,
                SolicitudPrestamoId = prestamo.SolicitudPrestamoId,
                UsuarioId = prestamo.UsuarioId,
                UsuarioNombre = ObtenerNombreCompleto(usuario),
                EjemplarId = prestamo.EjemplarId,
                TituloRecurso = recurso?.Titulo,
                FechaPrestamo = prestamo.FechaPrestamo,
                FechaLimite = prestamo.FechaLimite,
                FechaDevolucion = prestamo.FechaDevolucion,
                ObservacionDevolucion = prestamo.ObservacionDevolucion,
                Estado = prestamo.Estado
            };

            return OperationResult<PrestamoDto>.Ok(result, "Préstamo registrado correctamente.");
        }

        public async Task<OperationResult<PrestamoDto>> UpdateAsync(PrestamoDto dto)
        {
            var prestamo = await _prestamoRepository.GetEntityByIdAsync(dto.Id);

            if (prestamo is null)
            {
                return OperationResult<PrestamoDto>.Fail("El préstamo no existe.");
            }

            if (prestamo.Estado == EstadoPrestamo.Cerrado)
            {
                return OperationResult<PrestamoDto>.Fail("No se puede actualizar un préstamo cerrado.");
            }

            if (dto.FechaLimite <= prestamo.FechaPrestamo)
            {
                return OperationResult<PrestamoDto>.Fail("La fecha límite debe ser mayor que la fecha de préstamo.");
            }

            prestamo.FechaLimite = dto.FechaLimite;
            prestamo.ObservacionDevolucion = dto.ObservacionDevolucion;

            await _prestamoRepository.UpdateEntityAsync(prestamo);

            var result = await GetByIdAsync(prestamo.Id);

            return OperationResult<PrestamoDto>.Ok(result.Data!, "Préstamo actualizado correctamente.");
        }

        private static string? ObtenerNombreCompleto(Usuario? usuario)
        {
            if (usuario is null)
            {
                return null;
            }

            return $"{usuario.Nombre} {usuario.Apellido}".Trim();
        }

        public async Task<OperationResult> RemoveAsync(int id)
        {
            var prestamo = await _prestamoRepository.GetEntityByIdAsync(id);

            if (prestamo is null)
            {
                return OperationResult.Fail("El préstamo no existe.");
            }

            if (prestamo.Estado == EstadoPrestamo.Activo)
            {
                return OperationResult.Fail("No se puede eliminar un préstamo activo. Primero debe cerrarse o devolverse.");
            }

            await _prestamoRepository.RemoveEntityAsync(prestamo);

            return OperationResult.Ok("Préstamo eliminado correctamente.");

        }
    }
}