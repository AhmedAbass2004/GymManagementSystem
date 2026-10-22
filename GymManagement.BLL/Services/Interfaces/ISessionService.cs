using GymManagement.BLL.Common;
using GymManagement.BLL.ViewModels.Sessions;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct);
        Task<Result> CreateNewSessionAsync(CreateSessionViewModel model, CancellationToken ct);
        Task<IEnumerable<TrainerSelectViewModel>> GetAllTrainersToSelectAsync(CancellationToken ct);
        Task<IEnumerable<CategorySelectViewModel>> GetAllCategoriesToSelectAsync(
            CancellationToken ct
        );
        Task<SessionViewModel?> GetSessionDetails(int id, CancellationToken ct);
        Task<Result<SessionToUpdateVeiwModel>> GetSessionToUpdateAsync(
            int id,
            CancellationToken ct
        );
        Task<Result> UpdateSessionAsync(
            int id,
            SessionToUpdateVeiwModel model,
            CancellationToken ct
        );
        Task<Result> DeleteSessionAsync(int id, CancellationToken ct);
    }
}
