using SIGEBI.Domain.Entities.Catalogo;
using SIGEBI.Persistence.Base;
using SIGEBI.Persistence.Context;
using SIGEBI.Persistence.Interfaces.Catalogo;

namespace SIGEBI.Persistence.Repositories.Catalogo
{
    public class HistorialEjemplarRepository : BaseRepository<HistorialEjemplar>, IHistorialEjemplarRepository
    {
        public HistorialEjemplarRepository(SIGEBIContext context) : base(context)
        {

        }
    }
}
