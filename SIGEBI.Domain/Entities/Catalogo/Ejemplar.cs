using SIGEBI.Domain.Base;
using SIGEBI.Domain.Enums;

namespace SIGEBI.Domain.Entities.Catalogo
{
    public class Ejemplar : BaseEntity
    {
        public int RecursoBibliograficoId { get; set; }

        public EstadoEjemplar Estado { get; set; }
    }
}
