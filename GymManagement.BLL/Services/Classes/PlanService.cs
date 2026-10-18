using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Plans;
using GymManagement.DAL.Models;
using GymManagement.DAL.Reposatories.Interfaces;

namespace GymManagement.BLL.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PlanService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(
            CancellationToken ct = default
        )
        {
            var plans = await _unitOfWork.GetReposatory<Plan>().GetAllAsync(ct: ct);
            if (plans == null)
                return [];

            var models = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
            });
            return models;
        }

        public async Task<PlanViewModel?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            var plan = await _unitOfWork.GetReposatory<Plan>().GetByIdAsync(id, ct);
            if (plan == null)
                return null;

            return new PlanViewModel
            {
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                IsActive = plan.IsActive,
            };
        }

        public async Task<PlanToUpdateViewModel?> GetPlanToUpdateAsync(
            int id,
            CancellationToken ct = default
        )
        {
            var plan = await _unitOfWork.GetReposatory<Plan>().GetByIdAsync(id, ct);
            if (plan == null || !plan.IsActive)
                return null;

            var hasActiveMemberships = await _unitOfWork
                .GetReposatory<Membership>()
                .AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (hasActiveMemberships)
                return null;

            return new PlanToUpdateViewModel
            {
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
            };
        }

        public async Task<bool> TogglePlanActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await _unitOfWork.GetReposatory<Plan>().GetByIdAsync(id, ct);
            if (plan == null)
                return false;

            var hasActiveMemberships = await _unitOfWork
                .GetReposatory<Membership>()
                .AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (hasActiveMemberships && plan.IsActive)
                return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            _unitOfWork.GetReposatory<Plan>().Update(plan);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0;
        }

        public async Task<bool> UpdatePlanAsync(
            int id,
            PlanToUpdateViewModel model,
            CancellationToken ct = default
        )
        {
            var plan = await _unitOfWork.GetReposatory<Plan>().GetByIdAsync(id, ct);
            if (plan == null)
                return false;

            var hasActiveMemberships = await _unitOfWork
                .GetReposatory<Membership>()
                .AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (hasActiveMemberships)
                return false;

            plan.Description = model.Description;
            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            _unitOfWork.GetReposatory<Plan>().Update(plan);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0;
        }
    }
}
