using SIGEBI.Domain.Base;
using SIGEBI.Domain.Enums;

namespace SIGEBI.Domain.Entities.Penalidades
{
    public class Penalidad : BaseEntity
    {
        public int UsuarioId { get; set; }

        public int PrestamoId { get; set; }

        public string Motivo { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime? FechaResolucion { get; set; }

        public string? MotivoResolucion { get; set; }

        public int? UsuarioResolucionId { get; set; }

        public EstadoPenalizacion Estado { get; set; }
    }
}
