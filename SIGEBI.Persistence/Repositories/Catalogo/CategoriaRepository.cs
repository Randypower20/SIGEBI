using SIGEBI.Domain.Entities.Catalogo;
using SIGEBI.Persistence.Base;
using SIGEBI.Persistence.Context;
using SIGEBI.Persistence.Interfaces.Catalogo;

namespace SIGEBI.Persistence.Repositories.Catalogo
{
    public class CategoriaRepository : BaseRepository<Categoria>, ICategoriaRepository
    {
        public CategoriaRepository(SIGEBIContext context) : base(context) 
        {

        }
        
    }
}
