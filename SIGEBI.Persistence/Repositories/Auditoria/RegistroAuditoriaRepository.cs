using SIGEBI.Domain.Entities.Auditoria;
using SIGEBI.Persistence.Base;
using SIGEBI.Persistence.Context;
using SIGEBI.Persistence.Interfaces.Auditoria;

namespace SIGEBI.Persistence.Repositories.Auditoria
{
    public class RegistroAuditoriaRepository : BaseRepository<RegistroAuditoria>, IRegistroAuditoriaRepository
    {
        public RegistroAuditoriaRepository(SIGEBIContext context) : base(context)
        {

        }
    }
}
