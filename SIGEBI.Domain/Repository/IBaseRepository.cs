using SIGEBI.Domain.Base;
using System.Linq.Expressions;

namespace SIGEBI.Domain.Repository
{
        public interface IBaseRepository<TEntity> where TEntity : BaseEntity
        {
            Task SaveEntityAsync(TEntity entity);

            Task UpdateEntityAsync(TEntity entity);

            Task RemoveEntityAsync(TEntity entity);

            Task<TEntity?> GetEntityByIdAsync(int id);

            Task<List<TEntity>> GetAllAsync();

            Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> filter);
        }
}
