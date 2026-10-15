using System.Linq.Expressions;
using GymManagement.DAL.DbContexts;
using GymManagement.DAL.Models;
using GymManagement.DAL.Reposatories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.DAL.Reposatories.Classes
{
    public class GenericReposatory<TEntity> : IGenericReposatory<TEntity>
        where TEntity : BaseEntity, new()
    {
        private readonly GymDbContext _dbContext;

        public GenericReposatory(GymDbContext dbContext) => _dbContext = dbContext;

        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default) =>
            await _dbContext.Set<TEntity>().FindAsync(id, ct);

        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            _dbContext.Add(entity);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default)
        {
            _dbContext.Update(entity);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _dbContext.Remove(entity);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(
            bool tracking = false,
            CancellationToken ct = default
        )
        {
            var query = tracking
                ? _dbContext.Set<TEntity>()
                : _dbContext.Set<TEntity>().AsNoTracking();
            return await query.ToListAsync(ct);
        }

        public async Task<bool> AnyAsync(
            Expression<Func<TEntity, bool>> predicate,
            CancellationToken ct = default
        )
        {
            bool result = await _dbContext.Set<TEntity>().AnyAsync(predicate, ct);
            return result;
        }

        public async Task<TEntity?> FindFirstOrDefaultAsync(
            Expression<Func<TEntity, bool>> predicate,
            bool tracking = false,
            CancellationToken ct = default
        )
        {
            var query = tracking
                ? _dbContext.Set<TEntity>()
                : _dbContext.Set<TEntity>().AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate, ct);
        }
    }
}
