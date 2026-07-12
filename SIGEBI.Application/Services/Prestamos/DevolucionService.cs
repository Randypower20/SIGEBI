
using SIGEBI.Application.Base;
using SIGEBI.Application.Dtos.Prestamos;
using SIGEBI.Application.Interfaces.Prestamos;
using SIGEBI.Domain.Entities.Catalogo;
using SIGEBI.Domain.Enums;
using SIGEBI.Persistence.Interfaces.Catalogo;
using SIGEBI.Persistence.Interfaces.Prestamos;
using SIGEBI.Persistence.Interfaces.Usuarios;

namespace SIGEBI.Application.Services.Prestamos
{
    public class DevolucionService : IDevolucionService
    {
        private readonly IPrestamoRepository _prestamoRepository;
        private readonly IEjemplarRepository _ejemplarRepository;
        private readonly IRecursoBibliograficoRepository _recursoBibliograficoRepository;
        private readonly IHistorialEjemplarRepository _historialEjemplarRepository;
        private readonly IUsuarioRepository _usuarioRepository;

        public DevolucionService(
            IPrestamoRepository prestamoRepository,
            IEjemplarRepository ejemplarRepository,
            IRecursoBibliograficoRepository recursoBibliograficoRepository,
            IHistorialEjemplarRepository historialEjemplarRepository,
            IUsuarioRepository usuarioRepository)
        {
            _prestamoRepository = prestamoRepository;
            _ejemplarRepository = ejemplarRepository;
            _recursoBibliograficoRepository = recursoBibliograficoRepository;
            _historialEjemplarRepository = historialEjemplarRepository;
            _usuarioRepository = usuarioRepository;
        }

        public async Task<OperationResult<PrestamoDto>> RegistrarDevolucionAsync(RegistrarDevolucionDto dto)
        {
            var prestamo = await _prestamoRepository.GetEntityByIdAsync(dto.PrestamoId);

            if (prestamo is null)
            {
                return OperationResult<PrestamoDto>.Fail("El préstamo indicado no existe.");
            }

            if (prestamo.Estado == EstadoPrestamo.Cerrado)
            {
                return OperationResult<PrestamoDto>.Fail("El préstamo ya fue devuelto.");
            }

            var observacion = string.IsNullOrWhiteSpace(dto.Observacion) ? null : dto.Observacion.Trim();

            if (observacion?.Length > 500)
            {
                return OperationResult<PrestamoDto>.Fail("La observacion de devolucion no puede tener mas de 500 caracteres.");
            }

            var ejemplar = await _ejemplarRepository.GetEntityByIdAsync(prestamo.EjemplarId);

            if (ejemplar is null)
            {
                return OperationResult<PrestamoDto>.Fail("El ejemplar asociado al préstamo no existe.");
            }

            var estadoAnterior = ejemplar.Estado;
            var usuario = await _usuarioRepository.GetEntityByIdAsync(prestamo.UsuarioId);

            prestamo.FechaDevolucion = DateTime.Now;
            prestamo.ObservacionDevolucion = observacion;
            prestamo.Estado = EstadoPrestamo.Cerrado;

            await _prestamoRepository.UpdateEntityAsync(prestamo);

            ejemplar.Estado = EstadoEjemplar.Disponible;

            await _ejemplarRepository.UpdateEntityAsync(ejemplar);

            await _historialEjemplarRepository.SaveEntityAsync(new HistorialEjemplar
            {
                EjemplarId = ejemplar.Id,
                EstadoAnterior = estadoAnterior,
                EstadoNuevo = EstadoEjemplar.Disponible,
                FechaHora = DateTime.Now,
                UsuarioId = prestamo.UsuarioId
            });

            var recurso = await _recursoBibliograficoRepository.GetEntityByIdAsync(ejemplar.RecursoBibliograficoId);

            var result = new PrestamoDto
            {
                Id = prestamo.Id,
                SolicitudPrestamoId = prestamo.SolicitudPrestamoId,
                UsuarioId = prestamo.UsuarioId,
                UsuarioNombre = usuario is null ? null : $"{usuario.Nombre} {usuario.Apellido}".Trim(),
                EjemplarId = prestamo.EjemplarId,
                TituloRecurso = recurso?.Titulo,
                FechaPrestamo = prestamo.FechaPrestamo,
                FechaLimite = prestamo.FechaLimite,
                FechaDevolucion = prestamo.FechaDevolucion,
                ObservacionDevolucion = prestamo.ObservacionDevolucion,
                Estado = prestamo.Estado
            };

            return OperationResult<PrestamoDto>.Ok(result, "Devolución registrada correctamente.");
        }
    }
}
