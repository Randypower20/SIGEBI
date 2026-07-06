
using SIGEBI.Domain.Entities.Catalogo;
using SIGEBI.Persistence.Base;
using SIGEBI.Persistence.Context;
using SIGEBI.Persistence.Interfaces.Catalogo;

namespace SIGEBI.Persistence.Repositories.Catalogo
{
    public class EjemplarRepository : BaseRepository<Ejemplar>, IEjemplarRepository
    {
        public EjemplarRepository(SIGEBIContext context) : base(context) 
        {

        }
    }
}
