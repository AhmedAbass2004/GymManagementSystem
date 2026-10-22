using GymManagement.DAL.Models;

namespace GymManagement.DAL.Reposatories.Interfaces
{
    public interface IUnitOfWork
    {
        IGenericReposatory<TEntity> GetReposatory<TEntity>()
            where TEntity : BaseEntity, new();

        Task<int> SaveChangesAsync(CancellationToken ct);

        ISessionReposatory SessionRepo { get; }
    }
}
