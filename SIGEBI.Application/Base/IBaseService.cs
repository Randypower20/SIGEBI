namespace SIGEBI.Application.Base
{
    public interface IBaseService<TDto, TSaveDto, TUpdateDto>
    {
        Task<OperationResult<List<TDto>>> GetAllAsync();

        Task<OperationResult<TDto>> GetByIdAsync(int id);

        Task<OperationResult<TDto>> SaveAsync(TSaveDto dto);

        Task<OperationResult<TDto>> UpdateAsync(TUpdateDto dto);

        Task<OperationResult> RemoveAsync(int id);
    }
}
