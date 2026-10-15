using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanService _planService;

        public PlansController(IPlanService planService) => _planService = planService;

        public async Task<IActionResult> Index()
        {
            var plans = await _planService.GetAllPlansAsync();
            return View(plans);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var plan = await _planService.GetPlanByIdAsync(id, ct);
            if (plan == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        [HttpPost]
        public async Task<IActionResult> Activate(int id, CancellationToken ct)
        {
            var result = await _planService.TogglePlanActivationAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Plan activation toggled successfully.";
            else
                TempData["ErrorMessage"] = "Failed to toggle plan activation.";

            return RedirectToAction(nameof(Index));
        }

        #region Edit Plan
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var model = await _planService.GetPlanToUpdateAsync(id, ct);
            if (model == null)
            {
                TempData["ErrorMessage"] = "Plan Is Not Found Or Can't Be Edited";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(
            int id,
            PlanToUpdateViewModel model,
            CancellationToken ct
        )
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _planService.UpdatePlanAsync(id, model, ct);
            if (result)
                TempData["SuccessMessage"] = "Plan Is Updated Successfuly";
            else
                TempData["ErrorMessage"] = "Failed To Update";

            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
