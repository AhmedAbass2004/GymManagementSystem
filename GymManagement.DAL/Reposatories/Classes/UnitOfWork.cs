using GymManagement.DAL.DbContexts;
using GymManagement.DAL.Models;
using GymManagement.DAL.Reposatories.Interfaces;

namespace GymManagement.DAL.Reposatories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly GymDbContext _dbContext;
        private Dictionary<string, Object> repos = [];

        public UnitOfWork(GymDbContext dbContext, ISessionReposatory sessionRepo)
        {
            _dbContext = dbContext;
            SessionRepo = sessionRepo;
        }

        public ISessionReposatory SessionRepo { get; }

        public IGenericReposatory<TEntity> GetReposatory<TEntity>()
            where TEntity : BaseEntity, new()
        {
            var typeName = typeof(TEntity).Name;

            if (repos.TryGetValue(typeName, out var cashedRepo))
                return (GenericReposatory<TEntity>)cashedRepo;

            GenericReposatory<TEntity> repo = new(_dbContext);
            repos[typeName] = repo;
            return repo;
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct) =>
            await _dbContext.SaveChangesAsync(ct);
    }
}
