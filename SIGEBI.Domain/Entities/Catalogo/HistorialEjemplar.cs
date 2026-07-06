using SIGEBI.Domain.Base;
using SIGEBI.Domain.Enums;

namespace SIGEBI.Domain.Entities.Catalogo
{
    public class HistorialEjemplar : BaseEntity
    {
        public int EjemplarId { get; set; }

        public EstadoEjemplar EstadoAnterior { get; set; }

        public EstadoEjemplar EstadoNuevo { get; set; }

        public DateTime FechaHora { get; set; }

        public int? UsuarioId { get; set; }
    }
}
