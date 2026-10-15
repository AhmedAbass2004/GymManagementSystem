using System.Linq.Expressions;
using GymManagement.DAL.Models;

namespace GymManagement.DAL.Reposatories.Interfaces
{
    public interface IGenericReposatory<TEntity>
        where TEntity : BaseEntity, new()
    {
        Task<IEnumerable<TEntity>> GetAllAsync(
            bool tracking = false,
            CancellationToken ct = default
        );
        Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(TEntity entity, CancellationToken ct = default);
        Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default);
        Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default);
        Task<bool> AnyAsync(
            Expression<Func<TEntity, bool>> predicate,
            CancellationToken ct = default
        );
        Task<TEntity?> FindFirstOrDefaultAsync(
            Expression<Func<TEntity, bool>> predicate,
            bool tracking = false,
            CancellationToken ct = default
        );
    }
}
