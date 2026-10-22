using GymManagement.DAL.Models;

namespace GymManagement.DAL.Reposatories.Interfaces
{
    public interface ISessionReposatory : IGenericReposatory<Session>
    {
        Task<IEnumerable<Session>> GetAllSessionsWithTrainersAndCategries(CancellationToken ct);
        Task<Session?> GetSessionWithTrainerAndCategry(int id, CancellationToken ct);
    }
}
