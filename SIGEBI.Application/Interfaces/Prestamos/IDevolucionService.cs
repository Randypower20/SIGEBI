using SIGEBI.Application.Base;
using SIGEBI.Application.Dtos.Prestamos;

namespace SIGEBI.Application.Interfaces.Prestamos
{
    public interface IDevolucionService
    {
        Task<OperationResult<PrestamoDto>> RegistrarDevolucionAsync(RegistrarDevolucionDto dto);
    }
}
