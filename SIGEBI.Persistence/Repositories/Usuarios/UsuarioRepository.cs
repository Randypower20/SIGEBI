using SIGEBI.Domain.Entities.Usuarios;
using SIGEBI.Persistence.Base;
using SIGEBI.Persistence.Context;
using SIGEBI.Persistence.Interfaces.Usuarios;

namespace SIGEBI.Persistence.Repositories.Usuarios
{
    public class UsuarioRepository : BaseRepository<Usuario>,IUsuarioRepository
    {
        public UsuarioRepository(SIGEBIContext context) : base(context) 
        {

        }
    }
}
