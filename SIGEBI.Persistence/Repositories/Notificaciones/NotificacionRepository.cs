

using SIGEBI.Domain.Entities.Notificaciones;
using SIGEBI.Persistence.Base;
using SIGEBI.Persistence.Context;
using SIGEBI.Persistence.Interfaces.Notificaciones;

namespace SIGEBI.Persistence.Repositories.Notificaciones
{
    public class NotificacionRepository : BaseRepository<Notificacion>, INotificacionRepository
    {
        public NotificacionRepository(SIGEBIContext context) : base(context)
        {
            
        }
    }
}
