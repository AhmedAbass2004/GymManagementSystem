using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Sessions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagement.PL.Controllers
{
    public class SessionsController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionsController(ISessionService sessionService) =>
            _sessionService = sessionService;

        public async Task<IActionResult> Index(CancellationToken ct) =>
            View(await _sessionService.GetAllSessionAsync(ct));

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var model = await _sessionService.GetSessionDetails(id, ct);
            if (model is null)
            {
                TempData["ErrorMessage"] = "Session is not found";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        #region Add Session
        public async Task<IActionResult> CreateAsync(CancellationToken ct)
        {
            ViewBag.Trainers = new SelectList(
                await _sessionService.GetAllTrainersToSelectAsync(ct),
                "Id",
                "Name"
            );
            ViewBag.Categories = new SelectList(
                await _sessionService.GetAllCategoriesToSelectAsync(ct),
                "Id",
                "CategoryName"
            );
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            ViewBag.Trainers = new SelectList(
                await _sessionService.GetAllTrainersToSelectAsync(ct),
                "Id",
                "Name"
            );
            ViewBag.Categories = new SelectList(
                await _sessionService.GetAllCategoriesToSelectAsync(ct),
                "Id",
                "CategoryName"
            );

            var result = await _sessionService.CreateNewSessionAsync(model, ct);

            if (result.success)
            {
                TempData["SuccessMessage"] = "Session Created Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ViewBag.Trainers = new SelectList(
                    await _sessionService.GetAllTrainersToSelectAsync(ct),
                    "Id",
                    "Name"
                );
                ViewBag.Categories = new SelectList(
                    await _sessionService.GetAllCategoriesToSelectAsync(ct),
                    "Id",
                    "CategoryName"
                );

                TempData["ErrorMessage"] = result.errorMessage;
                return View(model);
            }
        }
        #endregion

        #region Edit Session
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var result = await _sessionService.GetSessionToUpdateAsync(id, ct);
            if (result.success)
            {
                ViewBag.Trainers = new SelectList(
                    await _sessionService.GetAllTrainersToSelectAsync(ct),
                    "Id",
                    "Name"
                );

                return View(result.value);
            }

            TempData["ErrorMessage"] = result.errorMessage;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Edit(
            int id,
            SessionToUpdateVeiwModel model,
            CancellationToken ct
        )
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Invalid Input Data";

                ViewBag.Trainers = new SelectList(
                    await _sessionService.GetAllTrainersToSelectAsync(ct),
                    "Id",
                    "Name"
                );

                return View(model);
            }

            var result = await _sessionService.UpdateSessionAsync(id, model, ct);

            if (result.success)
            {
                TempData["SuccessMessage"] = "Session Updated successfully";
                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = result.errorMessage;

            ViewBag.Trainers = new SelectList(
                await _sessionService.GetAllTrainersToSelectAsync(ct),
                "Id",
                "Name"
            );

            return View(model);
        }

        #endregion

        #region Delete Session
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetails(id, ct);
            if (session == null)
            {
                TempData["ErrorMessage"] = "Session Is Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _sessionService.DeleteSessionAsync(id, ct);

            TempData[result.success ? "SuccessMessage" : "ErrorMessage"] = result.success
                ? "Session Deleted Successfully"
                : result.errorMessage;

            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
