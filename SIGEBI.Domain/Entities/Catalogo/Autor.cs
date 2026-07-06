using SIGEBI.Domain.Base;

namespace SIGEBI.Domain.Entities.Catalogo
{
    public class Autor : BaseEntity
    {
        public string Nombre { get; set; }

        public string? Apellido { get; set; }
    }
}
