using SIGEBI.Domain.Base;
using SIGEBI.Domain.Enums;
namespace SIGEBI.Domain.Entities.Prestamos
{
    public class SolicitudPrestamo: BaseEntity
    {
        public int UsuarioId { get; set; }

        public int RecursoBibliograficoId { get; set; }

        public DateTime FechaSolicitud { get; set; }

        public EstadoSolicitud Estado { get; set; }

        public string? MotivoRechazo { get; set; }
    }
}
