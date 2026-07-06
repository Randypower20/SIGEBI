using SIGEBI.Domain.Base;

namespace SIGEBI.Domain.Entities.Usuarios
{
    public class TipoUsuario: BaseEntity
    {
        public string Nombre { get; set; }
        public string? Descripcion { get; set; }
    }
}
