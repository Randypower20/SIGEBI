using SIGEBI.Application.Base;
using SIGEBI.Application.Dtos.Prestamos;

namespace SIGEBI.Application.Interfaces.Prestamos
{
    public interface IPrestamoService : IBaseService<PrestamoDto, RegistrarPrestamoDto, PrestamoDto>
    {
    }
}
