using SIGEBI.Domain.Enums;

namespace SIGEBI.Application.Dtos.Notificaciones
{
    public class NotificacionDto
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }

        public string? UsuarioNombre { get; set; }

        public TipoEventoNotificacion TipoEvento { get; set; }

        public string Mensaje { get; set; } = string.Empty;

        public DateTime FechaEnvio { get; set; }

        public bool Leida { get; set; }
    }
}
