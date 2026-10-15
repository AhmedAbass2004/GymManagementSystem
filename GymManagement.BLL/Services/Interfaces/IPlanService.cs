using GymManagement.BLL.ViewModels.Plans;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface IPlanService
    {
        public Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        public Task<PlanViewModel?> GetPlanByIdAsync(int id, CancellationToken ct = default);
        public Task<PlanToUpdateViewModel?> GetPlanToUpdateAsync(
            int id,
            CancellationToken ct = default
        );
        public Task<bool> UpdatePlanAsync(
            int id,
            PlanToUpdateViewModel model,
            CancellationToken ct = default
        );
        public Task<bool> TogglePlanActivationAsync(int id, CancellationToken ct = default);
    }
}
