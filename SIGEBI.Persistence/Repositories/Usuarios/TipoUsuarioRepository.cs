using SIGEBI.Domain.Entities.Usuarios;
using SIGEBI.Persistence.Base;
using SIGEBI.Persistence.Context;
using SIGEBI.Persistence.Interfaces.Usuarios;

namespace SIGEBI.Persistence.Repositories.Usuarios
{
    public class TipoUsuarioRepository : BaseRepository<TipoUsuario>, ITipoUsuarioRepository
    {
        public TipoUsuarioRepository(SIGEBIContext context) : base(context)
        {

        }
    }
}
