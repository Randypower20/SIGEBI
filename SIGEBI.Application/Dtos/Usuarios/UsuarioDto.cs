using SIGEBI.Domain.Enums;

namespace SIGEBI.Application.Dtos.Usuarios
{
    public class UsuarioDto
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Apellido { get; set; } = string.Empty;

        public string Correo { get; set; } = string.Empty;

        public EstadoUsuario Estado { get; set; }

        public int TipoUsuarioId { get; set; }

        public string? TipoUsuarioNombre { get; set; }
    }
}
