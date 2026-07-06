using SIGEBI.Domain.Entities.Penalidades;
using SIGEBI.Persistence.Base;
using SIGEBI.Persistence.Context;
using SIGEBI.Persistence.Interfaces.Penalidades;
namespace SIGEBI.Persistence.Repositories.Penalidades
{
    public class PenalidadRepository : BaseRepository<Penalidad>,IPenalidadRepository
    {
        public PenalidadRepository(SIGEBIContext context) : base(context)
        {
            
        }
    }
}
