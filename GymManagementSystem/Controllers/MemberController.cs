using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        // Get all members
        public async Task<IActionResult> Index(CancellationToken ct =default)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        // get member details
        public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        #region Create
        //Get Create
        public async Task<IActionResult> Create()
        {
            return View();
        }

        //Post Create
        [HttpPost]
        public async Task<IActionResult>Create(CreateMemberViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result =await _memberService.CreateMemberAsync(model, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Member Created";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Email or Phone or DateOfBirth Invalid");
                return View(model);
            }
        }
        #endregion

        #region Edit

        [HttpGet]
        public async Task< IActionResult> Edit([FromRoute] int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        public async Task<IActionResult> Edit ([FromRoute]int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(model);
            var result = await _memberService.UpdateMemberAsync(id, model, ct);

            if(result)
            {
                TempData["SuccessMessage"] = "Member Updated";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed to Update Member");
                return View(model);
            }
        }
        #endregion

        #region Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm([FromRoute] int id, CancellationToken ct = default)
        {
            if(id<=0)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }

            var result = await _memberService.RemoveMemberAsync(id, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Member Deleted";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Cannot Delete this member";
                return RedirectToAction(nameof(Index));
            }
        }
        #endregion

    }
}
