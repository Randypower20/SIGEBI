using SIGEBI.Domain.Enums;

namespace SIGEBI.Application.Dtos.Prestamos
{
    public class SolicitudPrestamoDto
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }

        public string? UsuarioNombre { get; set; }

        public int RecursoBibliograficoId { get; set; }

        public string? TituloRecurso { get; set; }

        public DateTime FechaSolicitud { get; set; }

        public EstadoSolicitud Estado { get; set; }

        public string? MotivoRechazo { get; set; }
    }
}
