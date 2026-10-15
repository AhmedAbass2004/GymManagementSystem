using GymManagement.BLL.ViewModels.Trainers;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface ITrainerService
    {
        public Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(
            CancellationToken ct = default
        );
        public Task<TrainerViewModel?> GetTrainerDetailsAsync(
            int id,
            CancellationToken ct = default
        );
        public Task<bool> CreateTrainerAsync(
            CreateTrainerViewModel model,
            CancellationToken ct = default
        );
        public Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(
            int id,
            CancellationToken ct = default
        );
        public Task<bool> UpdateTrainerAsync(
            int id,
            TrainerToUpdateViewModel model,
            CancellationToken ct = default
        );
        public Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default);
    }
}
