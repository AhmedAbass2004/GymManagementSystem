using GymManagement.BLL.Services.Attachments;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.PL.Controllers
{
    public class MembersController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachmentService;

        public MembersController(IMemberService memberService, IAttachmentService attachmentService)
        {
            _memberService = memberService;
            _attachmentService = attachmentService;
        }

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
            var result = await _memberService.CreateMemberAsync(createMemberViewModel, ct);

            TempData[result.success ? "SuccessMessage" : "ErrorMessage"] = result.success
                ? "Member created successfully."
                : result.errorMessage;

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

        public async Task<IActionResult> GetMemberPhoto(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetialsAsync(id, ct);
            if (member is null || member.Photo is null)
                return NotFound();

            var result = _attachmentService.GetFile("MembersPhotos", member.Photo!);
            if (result.success)
            {
                return File(result.value.stream, result.value.contentType);
            }

            return NotFound();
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
                TempData["ErrorMessage"] = "Member Is Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct)
        {
            var result = await _memberService.DeleteMemberAsync(id, ct);

            TempData[result.success ? "SuccessMessage" : "ErrorMessage"] = result.success
                ? "Member Is Deleted Successfuly"
                : result.errorMessage;

            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
