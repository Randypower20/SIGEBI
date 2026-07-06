using SIGEBI.Domain.Enums;

namespace SIGEBI.Application.Dtos.Usuarios
{
    public class CrearUsuarioDto
    {
        public string Nombre { get; set; } = string.Empty;

        public string Apellido { get; set; } = string.Empty;

        public string Correo { get; set; } = string.Empty;

        public string Contrasena { get; set; } = string.Empty;

        public EstadoUsuario Estado { get; set; }

        public int TipoUsuarioId { get; set; }
    }
}
