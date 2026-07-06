using SIGEBI.Domain.Entities.Prestamos;
using SIGEBI.Persistence.Base;
using SIGEBI.Persistence.Context;
using SIGEBI.Persistence.Interfaces.Prestamos;

namespace SIGEBI.Persistence.Repositories.Prestamos
{
    public class SolicitudPrestamoRepository : BaseRepository<SolicitudPrestamo>, ISolicitudPrestamoRepository
    {
        public SolicitudPrestamoRepository(SIGEBIContext context) : base(context)
        {

        }
    }
}
