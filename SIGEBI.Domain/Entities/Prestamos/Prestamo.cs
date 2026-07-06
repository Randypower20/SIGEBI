using SIGEBI.Domain.Base;
using SIGEBI.Domain.Enums;

namespace SIGEBI.Domain.Entities.Prestamos
{
    public class Prestamo : BaseEntity
    {
        public int? SolicitudPrestamoId { get; set; }

        public int UsuarioId { get; set; }

        public int EjemplarId { get; set; }

        public DateTime FechaPrestamo { get; set; }

        public DateTime FechaLimite { get; set; }

        public DateTime? FechaDevolucion { get; set; }

        public string? ObservacionDevolucion { get; set; }

        public EstadoPrestamo Estado { get; set; }
    }
}
