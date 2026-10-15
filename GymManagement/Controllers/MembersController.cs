using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.PL.Controllers
{
    public class MembersController : Controller
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService) => _memberService = memberService;

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        #region Create Member
        [HttpGet]
        public IActionResult Create() => View();

        public async Task<IActionResult> CreateMember(
            CreateMemberViewModel createMemberViewModel,
            CancellationToken ct
        )
        {
            if (!ModelState.IsValid)
                return View(nameof(Create), createMemberViewModel);
            bool result = await _memberService.CreateMemberAsync(createMemberViewModel, ct);

            if (result)
                TempData["SuccessMessage"] = "Member created successfully.";
            else
                TempData["ErrorMessage"] = "Failed to create member.";

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Details
        public async Task<IActionResult> MemberDetails(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetialsAsync(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        public async Task<IActionResult> HealthRecordDetails(
            [FromRoute] int id,
            CancellationToken ct
        )
        {
            var healthRecord = await _memberService.GetMemberHealthRecordAsync(id, ct);
            if (healthRecord == null)
            {
                TempData["ErrorMessage"] = "Health record not found.";
                return RedirectToAction(nameof(MemberDetails));
            }
            return View(healthRecord);
        }
        #endregion

        #region Edit Member
        public async Task<IActionResult> EditMember(int id, CancellationToken ct)
        {
            var model = await _memberService.GetMemberToUpdateAsync(id, ct);
            if (model == null)
            {
                TempData["ErrorMessage"] = "Member Is Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditMember(
            [FromRoute] int id,
            MemberToUpdateViewModel model,
            CancellationToken ct
        )
        {
            if (!ModelState.IsValid)
                return View(nameof(Create), model);

            var result = await _memberService.UpdateMemberAsync(id, model, ct);
            if (result)
                TempData["SuccessMessage"] = "Member Is Updated Successfuly";
            else
                TempData["ErrorMessage"] = "Failed To Update";

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete Member
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetialsAsync(id, ct);
            if (member == null)
            {
                TempData["ErrorMassege"] = "Member Is Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct)
        {
            var result = await _memberService.DeleteMemberAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Member Is Deleted Successfuly";
            else
                TempData["ErrorMessage"] = "Failed To Delete";

            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
