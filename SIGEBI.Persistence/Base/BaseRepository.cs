using Microsoft.EntityFrameworkCore;
using SIGEBI.Domain.Base;
using SIGEBI.Domain.Repository;
using SIGEBI.Persistence.Context;
using System.Linq.Expressions;

namespace SIGEBI.Persistence.Base
{
    public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly SIGEBIContext _context;
        private readonly DbSet<TEntity> _entities;

        public BaseRepository(SIGEBIContext context)
        {
            _context = context;
            _entities = _context.Set<TEntity>();
        }

        public async Task SaveEntityAsync(TEntity entity)
        {
            entity.CreationDate = DateTime.Now;
            entity.Deleted = false;

            await _entities.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateEntityAsync(TEntity entity)
        {
            entity.ModifyDate = DateTime.Now;

            _entities.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveEntityAsync(TEntity entity)
        {
            entity.Deleted = true;
            entity.UserDeleted = entity.UserMod;
            entity.ModifyDate = DateTime.Now;

            _entities.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<TEntity?> GetEntityByIdAsync(int id)
        {
            return await _entities
                .FirstOrDefaultAsync(x => x.Id == id && !x.Deleted);
        }

        public async Task<List<TEntity>> GetAllAsync()
        {
            return await _entities
                .Where(x => !x.Deleted)
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> filter)
        {
            return await _entities
                .Where(x => !x.Deleted)
                .AnyAsync(filter);
        }
    }
}