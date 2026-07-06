
using SIGEBI.Domain.Base;

namespace SIGEBI.Domain.Entities.Catalogo
{
    public class Categoria: BaseEntity
    {
        public string Nombre { get; set; }

        public string? Descripcion { get; set; }
    }
}
