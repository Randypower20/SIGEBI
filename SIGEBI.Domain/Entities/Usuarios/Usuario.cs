
using SIGEBI.Domain.Base;
using SIGEBI.Domain.Enums;

namespace SIGEBI.Domain.Entities.Usuarios
{
    public class Usuario : BaseEntity
    {
        public string Nombre { get; set; }

        public string Apellido { get; set; }

        public string Correo { get; set; }

        public string ContrasenaHash { get; set; }

        public EstadoUsuario Estado { get; set; }

        public int TipoUsuarioId { get; set; }

    }
}
