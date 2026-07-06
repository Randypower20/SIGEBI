using SIGEBI.Domain.Base;
using SIGEBI.Domain.Enums;

namespace SIGEBI.Domain.Entities.Notificaciones
{
    public class Notificacion : BaseEntity
    {
        public int UsuarioId { get; set; }

        public TipoEventoNotificacion TipoEvento { get; set; }

        public string Mensaje { get; set; }

        public DateTime FechaEnvio { get; set; }

        public bool Leida { get; set; }
    }
}
