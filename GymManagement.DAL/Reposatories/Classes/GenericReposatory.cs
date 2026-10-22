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

        public void Add(TEntity entity) => _dbContext.Add(entity);

        public void Update(TEntity entity) => _dbContext.Update(entity);

        public void Delete(TEntity entity) => _dbContext.Remove(entity);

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

        public async Task<int> CountAsync(
            Expression<Func<TEntity, bool>>? predicate = null,
            CancellationToken ct = default
        )
        {
            predicate ??= x => true;
            return await _dbContext.Set<TEntity>().AsNoTracking().CountAsync(predicate, ct);
        }
    }
}
