using SIGEBI.Domain.Enums;

namespace SIGEBI.Application.Dtos.Prestamos
{
    public class PrestamoDto
    {
        public int Id { get; set; }

        public int? SolicitudPrestamoId { get; set; }

        public int UsuarioId { get; set; }

        public string? UsuarioNombre { get; set; }

        public int EjemplarId { get; set; }

        public string? TituloRecurso { get; set; }

        public DateTime FechaPrestamo { get; set; }

        public DateTime FechaLimite { get; set; }

        public DateTime? FechaDevolucion { get; set; }

        public string? ObservacionDevolucion { get; set; }

        public EstadoPrestamo Estado { get; set; }
    }
}
