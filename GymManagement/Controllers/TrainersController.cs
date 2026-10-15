using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Trainers;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.PL.Controllers
{
    public class TrainersController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainersController(ITrainerService trainerService) =>
            _trainerService = trainerService;

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var trainers = await _trainerService.GetAllTrainersAsync(ct);
            return View(trainers);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer Is Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        #region Add Trainer
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> CreateTrainer(
            CreateTrainerViewModel model,
            CancellationToken ct
        )
        {
            if (!ModelState.IsValid)
                return View(nameof(Create), model);

            bool result = await _trainerService.CreateTrainerAsync(model, ct);

            if (result)
                TempData["SuccessMessage"] = "Trainer Created Successfuly";
            else
                TempData["ErrorMessage"] = "Failed to Create Trainer";

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Edit Trainer
        public async Task<IActionResult> EditTrainer(int id, CancellationToken ct)
        {
            var model = await _trainerService.GetTrainerToUpdateAsync(id, ct);
            if (model == null)
            {
                TempData["ErrorMessage"] = "Trainer Is Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditTrainer(
            [FromRoute] int id,
            TrainerToUpdateViewModel model,
            CancellationToken ct
        )
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _trainerService.UpdateTrainerAsync(id, model, ct);
            if (result)
                TempData["SuccessMessage"] = "Trainer Is Updated Successfuly";
            else
                TempData["ErrorMessage"] = "Failed To Update";

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete Trainer
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer Is Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct)
        {
            bool result = await _trainerService.DeleteTrainerAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Trainer Is Deleted Successfuly";
            else
                TempData["ErrorMessage"] = "Failed To Delete";

            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
