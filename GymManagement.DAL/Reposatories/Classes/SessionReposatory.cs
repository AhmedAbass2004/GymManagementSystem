using GymManagement.DAL.DbContexts;
using GymManagement.DAL.Models;
using GymManagement.DAL.Reposatories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.DAL.Reposatories.Classes
{
    public class SessionReposatory : GenericReposatory<Session>, ISessionReposatory
    {
        private readonly GymDbContext _dbContext;

        public SessionReposatory(GymDbContext dbContext)
            : base(dbContext) => _dbContext = dbContext;

        public async Task<IEnumerable<Session>> GetAllSessionsWithTrainersAndCategries(
            CancellationToken ct
        )
        {
            var sessions = await _dbContext
                .Sessions.AsNoTracking()
                .Include(s => s.Trainer)
                .Include(s => s.Category)
                .ToListAsync(ct);

            return sessions;
        }

        public async Task<Session?> GetSessionWithTrainerAndCategry(int id, CancellationToken ct)
        {
            var session = await _dbContext
                .Sessions.Include(s => s.Trainer)
                .Include(s => s.Category)
                .FirstOrDefaultAsync(s => s.Id == id, ct);

            return session;
        }
    }
}
