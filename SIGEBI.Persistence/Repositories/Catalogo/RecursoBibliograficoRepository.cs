using SIGEBI.Domain.Entities.Catalogo;
using SIGEBI.Persistence.Base;
using SIGEBI.Persistence.Context;
using SIGEBI.Persistence.Interfaces.Catalogo;

namespace SIGEBI.Persistence.Repositories.Catalogo
{
    public class RecursoBibliograficoRepository : BaseRepository<RecursoBibliografico>, IRecursoBibliograficoRepository
    {
        public RecursoBibliograficoRepository(SIGEBIContext context) : base(context)
        {

        }
    }
}
