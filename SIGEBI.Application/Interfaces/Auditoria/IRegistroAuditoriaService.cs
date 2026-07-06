using SIGEBI.Application.Base;
using SIGEBI.Application.Dtos.Auditoria;

namespace SIGEBI.Application.Interfaces.Auditoria
{
    public interface IRegistroAuditoriaService 
    {
        Task<OperationResult<List<RegistroAuditoriaDto>>> GetAllAsync();

        Task<OperationResult<RegistroAuditoriaDto>> GetByIdAsync(int id);

        Task<OperationResult> RegistrarAsync(RegistroAuditoriaDto dto);
    }
}
